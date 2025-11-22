using System;
using Azure;
using Azure.Data.Tables;
namespace RetailMVC.Models
{
    public class Contracts : ITableEntity
    {
        public string PartitionKey { get; set; }   // "CONTRACT#" + CustomerId (to group contracts by customer)
        public string RowKey { get; set; }         // ContractId (GUID)
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Custom properties
        public string CustomerId { get; set; }     // Foreign key reference to CustomerEntity.RowKey
        public string FileName { get; set; }       // Original filename
        public string FilePath { get; set; }       // Path in Azure File Share
        public DateTime UploadedUtc { get; set; }
    }
}
