using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Data;

public static class ProductSeeder
{
    public static async Task SeedAsync(AppDbContext db, HttpClient client)
    {
        if (await db.Products.AnyAsync())
            return;

        var response = await client.GetFromJsonAsync<ProductResponse>("/products?limit=50");

        if (response is null || response.Products.Count == 0)
            throw new InvalidOperationException("Failed to retrieve products.");

        List<Product> products =
            [.. response.Products.Select(
                dto => new Product {
                    Name = dto.Title,
                    Description = dto.Description,
                    Category = dto.Category,
                    ImageUrl = dto.Thumbnail,
                    Price = Math.Round(dto.Price * 10m,2)
                })
            ];

        db.Products.AddRange(products);
        await db.SaveChangesAsync();

    }
    private record ProductResponse(List<ProductData> Products);
    private record ProductData(
        string Title,
        string Description,
        string Category,
        decimal Price,
        string Thumbnail);
}

