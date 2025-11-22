using Microsoft.AspNetCore.Identity;

namespace CMCS.Prototype.Models
{
    public class ApplicationUser : IdentityUser
    {
        //USER FIELDS FOR HR
        public string? FullName { get; set; }
        public string RoleDisplay { get; set; }
        }
}
