using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class OrdersModel(AppDbContext db, ICurrentUser currentUser) : PageModel
{
    public List<Order> Orders { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var orders = await db
            .Orders
            .Include(order => order.Items)
            .Where(order => order.UserId == currentUser.UserId).ToListAsync();

        this.Orders = orders;
        return Page();
    }
}
