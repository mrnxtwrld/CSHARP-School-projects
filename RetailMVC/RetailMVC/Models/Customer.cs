using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace RetailMVC.Models
{
    public class Customer : ITableEntity
    {
        // Required by Table Storage
        public string PartitionKey { get; set; } = "CUST";   // Group all customers under "CUST"
        public string RowKey { get; set; }                   // Acts like CustomerId (GUID)
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

     //custom properties
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
      public string PhoneNumber { get; set; }
        public DateTime CreatedUtc { get; set; }

    }
}
