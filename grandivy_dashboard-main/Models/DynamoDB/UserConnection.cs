using Amazon.DynamoDBv2.DataModel;
using System;

namespace Grandivydashboard.Models.DynamoDB
{
    [DynamoDBTable("UserConnections")] // Replace with your actual table name
    public class UserConnection
    {
        [DynamoDBHashKey]
        public string ConnectionId { get; set; }

        [DynamoDBProperty]
        public string DeviceId { get; set; }

        [DynamoDBProperty]
        public string UserId { get; set; }
    }
}