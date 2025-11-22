using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace RetailMVC.Models
{
    public class Order : ITableEntity
    {
        // partition key
        public string PartitionKey { get; set; }   // CustomerId (RowKey from CustomerEntity)
        public string RowKey { get; set; }         // OrderId (GUID)
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        //custom properties
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        // Navigation property to link to Customer
        
        // Additional properties can be added as needed
        // e.g., List of OrderItems, ShippingAddress, etc.
    }
}
