using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Pages.Dashboard.Products;

public class IndexModel(AppDbContext db) : PageModel
{

    public List<Product> Products { get; private set; } = [];

    [BindProperty]
    public ProductInput Input { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadProducts();
        return Page();
    }


    private async Task LoadProducts()
    {
        var products = await db.Products.ToListAsync();

        this.Products = products;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadProducts();
            return Page();
        }

        var product = new Product
        {
            Name = Input.Name,
            Description = Input.Description,
            Price = Input.Price,
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);

        if (product is null)
            return NotFound();

        db.Remove(product);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}
