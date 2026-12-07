using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Pages.Dashboard.Orders;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<Order> Orders { get; private set; } = [];

    public int TotalOrders => Orders.Count;

    public decimal TotalSales => Orders.Sum(order => order.CalculateTotal());
    public decimal AverageOrderValue => TotalOrders == 0 ? 0m : TotalSales / TotalOrders;
    public int TotalItemsSold => Orders.SelectMany(order => order.Items).Sum(item => item.Quantity);



    public async Task OnGetAsync()
    {
        this.Orders = await db
            .Orders
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();

    }
}
