using Bogus;
using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;
namespace RazorShoppingApp.Data;

public static class CustomerSeeder
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
    {
        if (await userManager.Users.AnyAsync(user => user.Email != null && user.Email.EndsWith("@demo.example")))
            return;

        var faker = new Faker<ApplicationUser>("nb_NO")
            .RuleFor(user => user.Email, f => f.Internet.Email(provider: "demo.example"))
            .RuleFor(user => user.UserName, (f, user) => user.Email)
            .RuleFor(user => user.Credit, f => f.Finance.Amount(5000, 250_000))
            .RuleFor(user => user.EmailConfirmed, true);

        var customers = faker.Generate(50);


        foreach (var customer in customers)
        {
            var createResult = await userManager.CreateAsync(customer, "Testing123!");

            if (!createResult.Succeeded)
            {
                throw new();
            }
            var roleResult = await userManager.AddToRoleAsync(customer, Roles.Customer);

            if (!roleResult.Succeeded)
            {
                throw new();
            }
        }
    }
}
