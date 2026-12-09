using System.ComponentModel.DataAnnotations;

namespace RazorShoppingApp.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = "uncategorized";

    public decimal Price { get; set; } = decimal.Zero;

    public string? ImageUrl { get; set; } = null;
}
