using Amazon.DynamoDBv2.DataModel;

namespace DeviceControl // Replace with your actual namespace
{
    [DynamoDBTable("UserSession")] // ✅ Must match the actual table name in DynamoDB exactly (case-sensitive)
    public class UserSession
    {
        [DynamoDBHashKey] // ✅ Primary key in DynamoDB
        public string UserId { get; set; }

        [DynamoDBProperty] // Optional, explicit mapping
        public string DeviceId { get; set; }

        [DynamoDBProperty]
        public DateTime LastActive { get; set; } // Acts as a sliding expiry
    }
}
