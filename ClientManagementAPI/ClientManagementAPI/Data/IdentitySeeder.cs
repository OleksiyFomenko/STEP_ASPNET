using ClientManagementAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace ClientManagementAPI.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();
            /*
            string[] roles =
            {
                "Admin",
                "Manager",
                "User"
            };
            */
            string role = "Admin";
            /*
            foreach (var role in roles)
            {
                var roleExists = await roleManager
                    .RoleExistsAsync(role);

                if (!roleExists)
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role)
                    );
                }
            }*/
            /*
            var roleExists = await roleManager
                    .RoleExistsAsync(role);
            if (!roleExists)
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role)
                );
            }
        }
        public static async Task SeedAdminAsync(
    IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var adminEmail = "admin@example.com";

            var admin = await userManager
                .FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Administrator",
                    EmailConfirmed = true,
                    RegistrationDate = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(
                    admin,
                    "Admin123!"
                );

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join("; ",
                            result.Errors.Select(e => e.Description))
                    );
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin,
                    "Admin"
                );

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "Не вдалося призначити роль Admin");
                }
            }*/
        }

    }
}
