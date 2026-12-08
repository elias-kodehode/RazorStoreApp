using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Common;
using RazorShoppingApp.Data.Repositories;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class IndexModel(
    AppDbContext db,
    BasketService basketService,
    ProductRepository productRepository) : PageModel
{
    public PagedResult<Product> Products { get; set; } = default!;


    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    public decimal? MinPrice { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    public decimal? MaxPrice { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    public OrderBy OrderBy { get; set; } = OrderBy.None;


    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;


    public Task OnGetAsync() => LoadProductsAsync();


    private async Task LoadProductsAsync()
    {
        PageNumber = Math.Max(1, PageNumber);

        this.Products = await productRepository.SearchProductsAsync(
            searchTerm: Search,
            minPrice: MinPrice,
            maxPrice: MaxPrice,
            orderBy: OrderBy,
            page: PageNumber);

    }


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


    //private record None;
    //private record Ascending;
    //private record Descending;

    //public readonly union OrderBy(None, Ascending, Descending);
}

