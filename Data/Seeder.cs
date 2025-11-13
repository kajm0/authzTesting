using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AuthZ_Testing_Platform.Data
{
    public static class Seeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roleNames = { "Admin", "Standard" };
            foreach (var roleName in roleNames)
            {
                if (await roleManager.FindByNameAsync(roleName) == null)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminUser = await userManager.FindByEmailAsync("admin@test.com");
            if (adminUser == null)
            {
                var user = new IdentityUser { UserName = "admin@test.com", Email = "admin@test.com", EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, "SecureP@ssword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                    await userManager.AddClaimAsync(user, new Claim("Anciennete", "25"));
                    await userManager.AddClaimAsync(user, new Claim("Department", "Finance"));
                }
            }
            var standardUser = await userManager.FindByEmailAsync("user@test.com");
            if (standardUser == null)
            {
                var user = new IdentityUser { UserName = "user@test.com", Email = "user@test.com", EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, "UserP@ssword456!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Standard");
                    await userManager.AddClaimAsync(user, new Claim("Anciennete", "5"));
                }
            }
        }
    }
}

