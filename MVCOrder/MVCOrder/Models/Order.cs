using System.ComponentModel.DataAnnotations;

namespace MVCOrder.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        
        public int Quantity { get; set; }
        public Customer Customer { get; set; }
        public Product Product { get; set; }

    }
}
