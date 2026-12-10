using Bogus;
using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;
namespace RazorShoppingApp.Data;

public static class CustomerSeeder
{
	public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
	{
		const int targetCustomerCount = 50;

		var existingCustomers = await userManager.Users.Where(user => user.Email != null && user.Email.EndsWith("@demo.example")).ToListAsync();

		foreach(var customer in existingCustomers)
		{
			if(!await userManager.IsInRoleAsync(customer, Roles.Customer))
			{
				var roleResult = await userManager.AddToRoleAsync(customer, Roles.Customer);
				roleResult.EnsureSucceeded();
			}
		}

		var remainingCustomers = targetCustomerCount - existingCustomers.Count;

		if(remainingCustomers <= 0)
			return;

		var faker = new Faker<ApplicationUser>("nb_NO")
			.RuleFor(user => user.Email, f => $"{f.Internet.UserName()}_{Guid.NewGuid():N}@demo.example")
			.RuleFor(user => user.UserName, (f, user) => user.Email)
			.RuleFor(user => user.Credit, f => f.Finance.Amount(5000, 250_000))
			.RuleFor(user => user.EmailConfirmed, true);

		var customers = faker.Generate(remainingCustomers);


		foreach(var customer in customers)
		{
			var createResult = await userManager.CreateAsync(customer, "Testing123!");
			createResult.EnsureSucceeded();

			var roleResult = await userManager.AddToRoleAsync(customer, Roles.Customer);
			roleResult.EnsureSucceeded();
		}
	}
}
