using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Pages.Dashboard.Orders;

public class ManageModel(AppDbContext db) : PageModel
{
    public Order Order { get; private set; } = default!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var order = await db
            .Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .Include(order => order.User)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null) return NotFound();


        this.Order = order;

        return Page();
    }
}
