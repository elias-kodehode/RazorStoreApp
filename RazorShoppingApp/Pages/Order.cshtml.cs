using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class OrderModel(
    AppDbContext db,
    ICurrentUser currentUser) : PageModel
{

    public Order Order { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var order = await db
            .Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            //.Include(order => order.User)
            .FirstOrDefaultAsync(order => order.Id == id && order.UserId == currentUser.UserId);

        if (order == null)
            return RedirectToPage("/Orders");


        this.Order = order;

        return Page();
    }
}
