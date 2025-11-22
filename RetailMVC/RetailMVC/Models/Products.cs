using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace RetailMVC.Models
{
    public class Products : ITableEntity
    {
        // partition key: ProductId
        public string PartitionKey { get; set; }   // e.g., "CATEGORY:Electronics"
        public string RowKey { get; set; }         // ProductId (GUID)
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        //custom properties
        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; }
        public string imageUrl { get; set; } // URL to the product image
        public DateTime UpdatedUtc { get; set; }
        // Navigation property to link to OrderItems if needed

        // public virtual ICollection<OrderItem> OrderItems { get; set; }
        // Additional properties can be added as needed
        // e.g., ImageUrl, Manufacturer, etc.
    }
}
