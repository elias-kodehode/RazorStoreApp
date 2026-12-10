using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Data.Repositories;
using RazorShoppingApp.Models;

namespace RazorShoppingApp.Pages.Dashboard;

public class IndexModel(
    OrderRepository orderRepository,
    ProductRepository productRepository) : PageModel
{
    public OrderStatistics Statistics { get; private set; } = default!;
    public int TotalProducts { get; private set; }
    public List<CategorySummary> Categories { get; private set; } = [];

    public async Task OnGetAsync()
    {
        this.Statistics = await orderRepository.GetOrderStatisticsAsync();
        this.TotalProducts = await productRepository.GetTotalProductCountAsync();
        this.Categories = await productRepository.GetCategoriesAsync();
    }
}
