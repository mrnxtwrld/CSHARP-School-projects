using CMCS.Prototype.Models;
using Microsoft.AspNetCore.Identity;

namespace CMCS.Prototype.Data
{
    public class IdentitySeed
    {
        public static async Task SeedRolesAndAdmin(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var roles = new[] { "Lecturer", "ProjectCoordinator", "AcademicManager", "HR", "Admin" };
            foreach (var r in roles)
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new IdentityRole(r));

            // create admin user if missing
            var admin = await userManager.FindByNameAsync("admin@cmcs.local");
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = "admin@cmcs.local", Email = "admin@cmcs.local", FullName = "System Admin" };
                await userManager.CreateAsync(admin, "Admin123!"); // change for production
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
