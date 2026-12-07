using Bogus;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Data;

public static class OrderSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Orders.AnyAsync(order => order.User.Email != null && order.User.Email.EndsWith("@demo.example")))
            return;

        var customers = await db
            .Users
            .Where(user => user.Email != null && user.Email.EndsWith("@demo.example"))
            .ToListAsync();

        var products = await db
            .Products
            .AsNoTracking()
            .ToListAsync();

        if (customers.Count == 0 || products.Count == 0)
            return;

        var faker = new Faker("nb_NO");

        List<Order> orders = [];

        foreach (var customer in customers)
        {
            int orderCount = faker.Random.Int(0, 10);

            for (int i = 0; i < orderCount; i++)
            {
                var order = new Order
                {
                    UserId = customer.Id,
                    CreatedAt = faker.Date.Recent(90, DateTime.UtcNow)
                };

                var selectedProducts = faker.PickRandom(
                    products,
                    faker.Random.Int(1, Math.Min(5, products.Count)));


                var orderItems = selectedProducts.Select(p => new OrderItem
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    Quantity = faker.Random.Int(1, 5)
                }).ToList();

                order.Items = orderItems;

                var total = order.CalculateTotal();

                if (customer.Credit < total)
                    continue;

                customer.Credit -= total;
                orders.Add(order);
            }
        }

        db.Orders.AddRange(orders);
        await db.SaveChangesAsync();
    }
}
