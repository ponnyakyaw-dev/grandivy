using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Grandivydashboard.Services
{
    public class DynamoDbService
    {
        private readonly IAmazonDynamoDB _dynamoDbClient;
        private readonly string _tableName;

        public DynamoDbService(IAmazonDynamoDB dynamoDbClient, string tableName = "UserConnections")
        {
            _dynamoDbClient = dynamoDbClient;
            _tableName = tableName;
        }

        /// <summary>
        /// Scans the entire DynamoDB table and returns all items
        /// </summary>
        /// <returns>A list of all items in the table as Dictionary<string, AttributeValue></returns>
        public async Task<List<Dictionary<string, AttributeValue>>> ScanAllItemsAsync()
        {
            var allItems = new List<Dictionary<string, AttributeValue>>();
            Dictionary<string, AttributeValue> lastEvaluatedKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = _tableName,
                    Limit = 100, // Number of items per page
                    ExclusiveStartKey = lastEvaluatedKey
                };

                var response = await _dynamoDbClient.ScanAsync(request);
                allItems.AddRange(response.Items);
                lastEvaluatedKey = response.LastEvaluatedKey?.Count > 0 ? response.LastEvaluatedKey : null;
                // OR simply: lastEvaluatedKey = response.LastEvaluatedKey;

            } while (lastEvaluatedKey != null);

            return allItems;
        }

        /// <summary>
        /// Scans the DynamoDB table with the specified filter and returns matching items
        /// </summary>
        /// <param name="filterExpression">Filter expression, e.g. "AttributeName = :value"</param>
        /// <param name="expressionAttributeValues">Values to use in filter expression</param>
        /// <returns>A list of matching items</returns>
        public async Task<List<Dictionary<string, AttributeValue>>> ScanWithFilterAsync(
            string filterExpression,
            Dictionary<string, AttributeValue> expressionAttributeValues)
        {
            var allItems = new List<Dictionary<string, AttributeValue>>();
            Dictionary<string, AttributeValue> lastEvaluatedKey = null;

            do
            {
                var request = new ScanRequest
                {
                    TableName = _tableName,
                    FilterExpression = filterExpression,
                    ExpressionAttributeValues = expressionAttributeValues,
                    Limit = 100,
                    ExclusiveStartKey = lastEvaluatedKey
                };

                var response = await _dynamoDbClient.ScanAsync(request);
                allItems.AddRange(response.Items);
                lastEvaluatedKey = response.LastEvaluatedKey?.Count > 0 ? response.LastEvaluatedKey : null;
                // OR simply: lastEvaluatedKey = response.LastEvaluatedKey;

            } while (lastEvaluatedKey != null);

            return allItems;
        }

        /// <summary>
        /// Scans the entire DynamoDB table and returns all items as typed objects
        /// </summary>
        /// <typeparam name="T">Type to convert DynamoDB items to</typeparam>
        /// <returns>List of typed objects</returns>
        public async Task<List<T>> ScanAllItemsAsync<T>() where T : class, new()
        {
            var allItems = await ScanAllItemsAsync();
            return ConvertToTypedList<T>(allItems);
        }

        /// <summary>
        /// Scans the DynamoDB table with the specified filter and returns matching items as typed objects
        /// </summary>
        /// <typeparam name="T">Type to convert DynamoDB items to</typeparam>
        /// <param name="filterExpression">Filter expression, e.g. "AttributeName = :value"</param>
        /// <param name="expressionAttributeValues">Values to use in filter expression</param>
        /// <returns>List of typed objects</returns>
        public async Task<List<T>> ScanWithFilterAsync<T>(
            string filterExpression,
            Dictionary<string, AttributeValue> expressionAttributeValues) where T : class, new()
        {
            var items = await ScanWithFilterAsync(filterExpression, expressionAttributeValues);
            return ConvertToTypedList<T>(items);
        }

        /// <summary>
        /// Helper method to convert DynamoDB items to typed objects
        /// </summary>
        private List<T> ConvertToTypedList<T>(List<Dictionary<string, AttributeValue>> items) where T : class, new()
        {
            var context = new DynamoDBContext(_dynamoDbClient);
            var result = new List<T>();

            foreach (var item in items)
            {
                var document = Document.FromAttributeMap(item);
                var typedItem = context.FromDocument<T>(document);
                result.Add(typedItem);
            }

            return result;
        }

        /// <summary>
        /// Performs a partial update on a DynamoDB item, only updating the specified attributes
        /// </summary>
        /// <param name="connectionId">Primary key ConnectionId</param>
        /// <param name="attributesToUpdate">Dictionary of attribute names and their new values</param>
        /// <returns>Result of the update operation</returns>
        public async Task<UpdateItemResponse> PartialUpdateByConnectionIdAsync(string connectionId, Dictionary<string, object> attributesToUpdate)
        {
            // Build update expression and expression attribute values
            var updateExpression = new List<string>();
            var expressionAttributeValues = new Dictionary<string, AttributeValue>();
            var expressionAttributeNames = new Dictionary<string, string>();

            int valueCounter = 0;
            foreach (var attribute in attributesToUpdate)
            {
                string placeholder = $":val{valueCounter}";
                string attributePlaceholder = $"#attr{valueCounter}";

                updateExpression.Add($"{attributePlaceholder} = {placeholder}");
                expressionAttributeNames.Add(attributePlaceholder, attribute.Key);
                expressionAttributeValues.Add(placeholder, ConvertToAttributeValue(attribute.Value));

                valueCounter++;
            }

            var request = new UpdateItemRequest
            {
                TableName = _tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "ConnectionId", new AttributeValue { S = connectionId } }
                },
                UpdateExpression = $"SET {string.Join(", ", updateExpression)}",
                ExpressionAttributeValues = expressionAttributeValues,
                ExpressionAttributeNames = expressionAttributeNames,
                ReturnValues = ReturnValue.ALL_NEW
            };

            return await _dynamoDbClient.UpdateItemAsync(request);
        }

        /// <summary>
        /// Performs a partial update on a DynamoDB item using DeviceId as key
        /// </summary>
        public async Task<UpdateItemResponse> PartialUpdateByDeviceIdAsync(string deviceId, Dictionary<string, object> attributesToUpdate)
        {
            // Similar to above but using DeviceId as the key
            var updateExpression = new List<string>();
            var expressionAttributeValues = new Dictionary<string, AttributeValue>();
            var expressionAttributeNames = new Dictionary<string, string>();

            int valueCounter = 0;
            foreach (var attribute in attributesToUpdate)
            {
                string placeholder = $":val{valueCounter}";
                string attributePlaceholder = $"#attr{valueCounter}";

                updateExpression.Add($"{attributePlaceholder} = {placeholder}");
                expressionAttributeNames.Add(attributePlaceholder, attribute.Key);
                expressionAttributeValues.Add(placeholder, ConvertToAttributeValue(attribute.Value));

                valueCounter++;
            }

            var request = new UpdateItemRequest
            {
                TableName = _tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "DeviceId", new AttributeValue { S = deviceId } }
                },
                UpdateExpression = $"SET {string.Join(", ", updateExpression)}",
                ExpressionAttributeValues = expressionAttributeValues,
                ExpressionAttributeNames = expressionAttributeNames,
                ReturnValues = ReturnValue.ALL_NEW
            };

            return await _dynamoDbClient.UpdateItemAsync(request);
        }

        /// <summary>
        /// Performs a partial update on a DynamoDB item using UserId as key
        /// </summary>
        public async Task<UpdateItemResponse> PartialUpdateByUserIdAsync(string userId, Dictionary<string, object> attributesToUpdate)
        {
            // Similar to above but using UserId as the key
            var updateExpression = new List<string>();
            var expressionAttributeValues = new Dictionary<string, AttributeValue>();
            var expressionAttributeNames = new Dictionary<string, string>();

            int valueCounter = 0;
            foreach (var attribute in attributesToUpdate)
            {
                string placeholder = $":val{valueCounter}";
                string attributePlaceholder = $"#attr{valueCounter}";

                updateExpression.Add($"{attributePlaceholder} = {placeholder}");
                expressionAttributeNames.Add(attributePlaceholder, attribute.Key);
                expressionAttributeValues.Add(placeholder, ConvertToAttributeValue(attribute.Value));

                valueCounter++;
            }

            var request = new UpdateItemRequest
            {
                TableName = _tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "UserId", new AttributeValue { S = userId } }
                },
                UpdateExpression = $"SET {string.Join(", ", updateExpression)}",
                ExpressionAttributeValues = expressionAttributeValues,
                ExpressionAttributeNames = expressionAttributeNames,
                ReturnValues = ReturnValue.ALL_NEW
            };

            return await _dynamoDbClient.UpdateItemAsync(request);
        }

        /// <summary>
        /// Conditionally updates a record only if it exists
        /// </summary>
        public async Task<UpdateItemResponse> ConditionalUpdateAsync(
            string connectionId,
            Dictionary<string, object> attributesToUpdate,
            Dictionary<string, object> conditionAttributes = null)
        {
            // Build update expression and expression attribute values
            var updateExpression = new List<string>();
            var expressionAttributeValues = new Dictionary<string, AttributeValue>();
            var expressionAttributeNames = new Dictionary<string, string>();

            int valueCounter = 0;
            foreach (var attribute in attributesToUpdate)
            {
                string placeholder = $":val{valueCounter}";
                string attributePlaceholder = $"#attr{valueCounter}";

                updateExpression.Add($"{attributePlaceholder} = {placeholder}");
                expressionAttributeNames.Add(attributePlaceholder, attribute.Key);
                expressionAttributeValues.Add(placeholder, ConvertToAttributeValue(attribute.Value));

                valueCounter++;
            }

            var request = new UpdateItemRequest
            {
                TableName = _tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "ConnectionId", new AttributeValue { S = connectionId } }
                },
                UpdateExpression = $"SET {string.Join(", ", updateExpression)}",
                ExpressionAttributeValues = expressionAttributeValues,
                ExpressionAttributeNames = expressionAttributeNames,
                ReturnValues = ReturnValue.ALL_NEW
            };

            // Add conditional expression if conditions are provided
            if (conditionAttributes != null && conditionAttributes.Count > 0)
            {
                var conditionExpressions = new List<string>();

                foreach (var condition in conditionAttributes)
                {
                    string placeholder = $":cond{valueCounter}";
                    string attributePlaceholder = $"#cond{valueCounter}";

                    conditionExpressions.Add($"{attributePlaceholder} = {placeholder}");
                    expressionAttributeNames.Add(attributePlaceholder, condition.Key);
                    expressionAttributeValues.Add(placeholder, ConvertToAttributeValue(condition.Value));

                    valueCounter++;
                }

                request.ConditionExpression = string.Join(" AND ", conditionExpressions);
            }

            return await _dynamoDbClient.UpdateItemAsync(request);
        }

        /// <summary>
        /// Helper method to convert C# types to DynamoDB AttributeValue
        /// </summary>
        private AttributeValue ConvertToAttributeValue(object value)
        {
            if (value == null)
                return new AttributeValue { NULL = true };

            switch (value)
            {
                case string strValue:
                    return new AttributeValue { S = strValue };

                case int intValue:
                case long longValue:
                case float floatValue:
                case double doubleValue:
                case decimal decimalValue:
                    return new AttributeValue { N = value.ToString() };

                case bool boolValue:
                    return new AttributeValue { BOOL = boolValue };

                case DateTime dateValue:
                    return new AttributeValue { S = dateValue.ToString("o") }; // ISO 8601 format

                case List<string> strList:
                    return new AttributeValue { SS = strList };

                case List<int> intList:
                case List<long> longList:
                case List<double> doubleList:
                    var stringList = new List<string>();
                    foreach (var item in (System.Collections.IEnumerable)value)
                    {
                        stringList.Add(item.ToString());
                    }
                    return new AttributeValue { NS = stringList };

                case Dictionary<string, object> mapValue:
                    var attributeMap = new Dictionary<string, AttributeValue>();
                    foreach (var kvp in mapValue)
                    {
                        attributeMap.Add(kvp.Key, ConvertToAttributeValue(kvp.Value));
                    }
                    return new AttributeValue { M = attributeMap };

                default:
                    return new AttributeValue { S = value.ToString() };
            }
        }
    }
}