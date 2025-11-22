namespace ABCMVC.Models
{
    public class OrderSql
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public double TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
