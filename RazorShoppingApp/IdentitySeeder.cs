using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;

namespace RazorShoppingApp;

public static class IdentitySeeder
{

    private const string AdminEmail = "admin@admin.com";
    private const string AdminPassword = "Admin123!";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();


        if (!await roleManager.RoleExistsAsync(Roles.Customer))
            EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(Roles.Customer)));

        if (!await roleManager.RoleExistsAsync(Roles.Admin))
            EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(Roles.Admin)));


        var adminUser = await userManager.FindByEmailAsync(AdminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = "Admin",
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, AdminPassword);
            EnsureSucceeded(result);
        }

        if (!await userManager.IsInRoleAsync(adminUser, Roles.Admin))
            EnsureSucceeded(await userManager.AddToRoleAsync(adminUser, Roles.Admin));

        var users = await userManager.Users.ToListAsync();

        foreach (var user in users)
        {
            if (!await userManager.IsInRoleAsync(user, Roles.Customer))
                EnsureSucceeded(await userManager.AddToRoleAsync(user, Roles.Customer));
        }

    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(x => x.Description)));
    }
}
