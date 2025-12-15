//using IdeaNest.Models;
//using Microsoft.AspNetCore.Identity;

//namespace IdeaNest.Services
//{
//    public static class DataSeeder
//    {
//        public static async Task SeedRolesAndAdminAsync(
//            RoleManager<IdentityRole> roleManager,
//            UserManager<CurrentUser> userManager)
//        {
//            // ✅ 1. Ensure roles exist
//            string[] roleNames = { "Admin", "Editor", "User" };
//            foreach (var role in roleNames)
//            {
//                if (!await roleManager.RoleExistsAsync(role))
//                {
//                    await roleManager.CreateAsync(new IdentityRole(role));
//                }
//            }

//            // ✅ 2. Create default admin user (only if none exists)
//            string adminEmail = "admin@ideanest.com";
//            string adminPassword = "Admin@123"; // ⚠️ change later or move to config

//            var adminUser = await userManager.FindByEmailAsync(adminEmail);
//            if (adminUser == null)
//            {
//                var newAdmin = new CurrentUser
//                {
//                    UserName = adminEmail,
//                    Email = adminEmail,
//                    EmailConfirmed = true,
//                    IsAdmin = true,
//                    Role = "Admin",
//                    Metadata = new Dictionary<string, object>
//                    {
//                        { "CreatedAt", DateTime.UtcNow },
//                    }
//                };

//                var result = await userManager.CreateAsync(newAdmin, adminPassword);
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(newAdmin, "Admin");
//                }
//            }
//        }
//    }
//}
