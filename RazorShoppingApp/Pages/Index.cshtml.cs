using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Common;
using RazorShoppingApp.Data.Repositories;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;
using System.ComponentModel.DataAnnotations;

namespace RazorShoppingApp.Pages;

public class IndexModel(
    BasketService basketService,
    ProductRepository productRepository) : PageModel
{
    public PagedResult<Product> Products { get; set; } = default!;


    [BindProperty(SupportsGet = true)]
    [StringLength(100)]
    public string? Search { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MinPrice { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MaxPrice { get; set; } = null;


    [BindProperty(SupportsGet = true)]
    [EnumDataType(typeof(ProductSort))]
    public ProductSort Sorting { get; set; } = ProductSort.Default;


    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; } = null;

    public int TotalProductCount { get; private set; }

    public List<CategorySummary> Categories { get; private set; } = [];
    public async Task<IActionResult> OnGetAsync()
    {
        ValidateFilters();

        this.TotalProductCount = await productRepository.GetTotalProductCountAsync();
        this.Categories = await productRepository.GetCategoriesAsync();
        if (!ModelState.IsValid)
        {
            Products = new([], 0, 1, 12);
            return Page();
        }

        this.PageNumber = Math.Max(1, PageNumber);



        this.Products = await productRepository.SearchProductsAsync(
            searchTerm: Search,
            category: Category,
            minPrice: MinPrice,
            maxPrice: MaxPrice,
            sorting: Sorting,
            page: PageNumber);




        if (this.PageNumber > this.Products.TotalPages && this.Products.TotalPages > 0)
        {
            return RedirectToPage("/Index", new
            {
                Search,
                MinPrice,
                MaxPrice,
                Sorting,
                PageNumber = Products.TotalPages
            });
        }
        return Page();
    }



    public async Task<IActionResult> OnGetProductDetailsAsync(int id)
    {
        var product = await productRepository.GetProductByIdAsync(id);

        if (product is null)
            return NotFound();

        return Partial("_ProductDetails", product);
    }

    public async Task<IActionResult> OnPostAddToBasketAsync(int productId)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();

        var result = await basketService.AddProductAsync(productId);

        return result switch
        {
            ResultCases.ProductNotFound => ShowError("Product not found"),
            ResultCases.ProductAdded => RedirectToProducts(),
            ResultCases.InvalidQuantity error => ShowError("Invalid Quantity: " + error.Quantity)
        };
    }


    private RedirectToPageResult ShowError(string message)
    {
        this.TempData["Error"] = message;
        return RedirectToPage();
    }

    private RedirectToPageResult RedirectToProducts() => RedirectToPage("/Index", new
    {
        Search,
        Category,
        MinPrice,
        MaxPrice,
        Sorting = Sorting == ProductSort.Default ? (ProductSort?)null : Sorting,
        PageNumber = PageNumber <= 1 ? (int?)null : PageNumber
    });

    private void ValidateFilters()
    {
        if (MinPrice > MaxPrice)
            ModelState.AddModelError(nameof(MaxPrice),
                "Maximum price must be greater than or equal to minimum price");
    }

}

