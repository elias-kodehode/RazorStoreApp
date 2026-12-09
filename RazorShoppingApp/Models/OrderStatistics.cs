namespace RazorShoppingApp.Models;

public sealed record OrderStatistics(
    int TotalOrders,
    decimal TotalSales,
    int TotalItemsSold)
{
    public decimal AverageOrderValue => TotalOrders == 0 ? 0m : TotalSales / TotalOrders;
}
