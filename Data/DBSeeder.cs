using Microsoft.AspNetCore.Identity;

namespace FashionHub.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            var userMgr = service.GetRequiredService<UserManager<ApplicationUser>>();
            var roleMgr = service.GetRequiredService<RoleManager<IdentityRole>>();

            // Create Roles
            if (!await roleMgr.RoleExistsAsync("Admin"))
            {
                await roleMgr.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleMgr.RoleExistsAsync("User"))
            {
                await roleMgr.CreateAsync(new IdentityRole("User"));
            }

            // Create Admin User
            string adminEmail = "admin@fashionhub.com";

            var adminUser = await userMgr.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userMgr.CreateAsync(adminUser, "Admin@123");
                await userMgr.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
