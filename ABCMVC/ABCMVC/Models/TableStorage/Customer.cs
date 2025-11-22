using Azure;
using System.ComponentModel.DataAnnotations;
using Azure.Data.Tables;
namespace ABCMVC.Models
{
    public class Customer : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        // Additional properties for the Customer entity
    
        [Key]
        public int Customer_Id { get; set; }
        public string? Customer_Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedUtc { get; set; }
    }
}
