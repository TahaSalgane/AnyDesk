using HelpDeskSystem.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskSystem.Data.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // Seed Roles
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = service.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "SupportAgent", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@helpdesk.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Administrator",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        public static async Task SeedCategoriesAsync(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Hardware", Description = "Issues with physical devices like laptops, monitors, etc." },
                    new Category { Name = "Software", Description = "Issues with applications, OS, or specialized software." },
                    new Category { Name = "Network", Description = "Connectivity, VPN, or internet-related issues." },
                    new Category { Name = "Access/Security", Description = "Password resets, permissions, or security concerns." },
                    new Category { Name = "Other", Description = "General inquiries and miscellaneous issues." }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
