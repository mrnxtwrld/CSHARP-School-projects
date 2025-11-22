using Azure;
using Azure.Data.Tables;
using System.ComponentModel.DataAnnotations;

namespace ABCMVC.Models.TableStorage
{
    public class Product : ITableEntity
    {
        //Implementation of ITableEntity properties
        public string? PartitionKey { get; set; } 
        public string? RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        
        [Key]
        public int Product_Id { get; set; }
        public string? Product_Name { get; set; }
        public double Price { get; set; }
        public string? Description { get; set; }
        public double Stock { get; set; }
        public string? ImageUrl { get; set; }
    }
}
