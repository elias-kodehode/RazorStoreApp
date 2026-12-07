using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class IndexModel(
    AppDbContext db,
    BasketService basketService) : PageModel
{
    public List<Product> Products { get; set; } = [];

    public Task OnGetAsync() => LoadProductsAsync();
    public OrderBy ProductOrderBy { get; private set; } = new Descending();

    private async Task LoadProductsAsync()
    {
        //this.Products = await db.Products.ToListAsync();
        this.Products = [.. (await db
            .Database
            .GetDbConnection()
            .QueryAsync<Product>($"""
            SELECT Id, Name, Description, Price, ImageUrl 
            FROM Products
            WHERE Price > 500
            ORDER BY Price {OrderBySql}
            """))];
    }


    public string OrderBySql => ProductOrderBy switch
    {
        None => "",
        Ascending => "ASC",
        Descending => "DESC"
    };
    public async Task<IActionResult> OnGetProductDetailsAsync(int id)
    {
        var product = await db.Products.FindAsync(id);

        if (product is null)
            return NotFound();

        return Partial("_ProductDetails", product);
    }

    public async Task<IActionResult> OnPostAddToBasketAsync(int productId)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return Challenge();

        var result = await basketService.AddProductAsync(productId);

        return result switch
        {
            ResultCases.ProductNotFound => ShowError("Product not found"),
            ResultCases.ProductAdded => RedirectToPage(),
            ResultCases.InvalidQuantity error => ShowError("Invalid Quantity: " + error.Quantity)
        };
    }


    private RedirectToPageResult ShowError(string message)
    {
        this.TempData["Error"] = message;
        return RedirectToPage();
    }


    private record None;
    private record Ascending;
    private record Descending;

    public readonly union OrderBy(None, Ascending, Descending);
}

