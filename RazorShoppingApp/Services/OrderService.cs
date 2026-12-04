using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Orders;

namespace RazorShoppingApp.Services;

public class OrderService(
    AppDbContext db,
    BasketService basketService,
    ICurrentUser currentUser)
{
    public async Task<CheckoutResult> CheckoutAsync()
    {
        if (!currentUser.IsAuthenticated) throw new UnauthorizedAccessException();

        var basket = await basketService.GetBasketAsync();

        if (basket is null) return new ResultCases.BasketNotFound();

        if (basket.Items.Count == 0) return new ResultCases.EmptyBasket();

        var user = await currentUser.GetUserAsync() ?? throw new InvalidOperationException("The authenticated user no longer exists.");

        var totalPrice = basket.CalculateTotal();

        if (user.Credit < totalPrice)
            return new ResultCases.InsufficientCredit(totalPrice, user.Credit);


        List<OrderItem> items = [.. basket.Items.Select(item => new OrderItem
        {
            ProductName = item.Product.Name,
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = item.Product.Price,
        })];

        var order = new Order
        {
            Items = items,
            UserId = user.Id,
        };

        db.Orders.Add(order);
        db.Baskets.Remove(basket);
        user.Credit -= totalPrice;


        await db.SaveChangesAsync();

        return new ResultCases.CheckoutSuccess(order);
    }
}
