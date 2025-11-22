using System.ComponentModel.DataAnnotations;

namespace MVCOrder.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public List<Order> Orders { get; set; }
    }
}
