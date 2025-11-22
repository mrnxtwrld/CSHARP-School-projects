namespace ABCMVC.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; }

        public string ProductId { get; set; }
        
        public int Quantity { get; set; }
    }
}
