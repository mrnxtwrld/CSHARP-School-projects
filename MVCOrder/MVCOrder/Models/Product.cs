using System.ComponentModel.DataAnnotations;

namespace MVCOrder.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public List<Order> Orders { get; set; }
    }
}
