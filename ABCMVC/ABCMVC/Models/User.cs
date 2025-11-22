using ABCMVC.Models.TableStorage;
using System.ComponentModel.DataAnnotations;

namespace ABCMVC.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Customer"; // e.g., "Admin" or "Customer"
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

       
    }
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }
}
