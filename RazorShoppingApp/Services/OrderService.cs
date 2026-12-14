using RazorShoppingApp.Enums;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Orders;
using RazorShoppingApp.Services.Payments;

namespace RazorShoppingApp.Services;

public class OrderService(
	IPaymentProvider paymentProvider,
	AppDbContext db,
	BasketService basketService,
	ICurrentUser currentUser)
{
	public async Task<CheckoutResult> CheckoutAsync()
	{
		if(!currentUser.IsAuthenticated)
			throw new UnauthorizedAccessException();

		var basket = await basketService.GetBasketAsync();

		if(basket is null)
			return new ResultCases.BasketNotFound();

		if(basket.Items.Count == 0)
			return new ResultCases.EmptyBasket();

		var user = await currentUser.GetUserAsync() ?? throw new InvalidOperationException("The authenticated user no longer exists.");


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
			User = user,
			PaymentStatus = PaymentStatus.Pending,
			PaymentMethod = paymentProvider.Method
		};


		var paymentResult = await paymentProvider.ProcessPaymentAsync(order);

		switch(paymentResult)
		{
			case ResultCases.PaymentSuccess:
				order.PaymentStatus = PaymentStatus.Completed;
				db.Orders.Add(order);
				db.Baskets.Remove(basket);
				await db.SaveChangesAsync();
				return new ResultCases.CheckoutSuccess(order);


			case ResultCases.InsufficientCredit insufficientCredit:
				return insufficientCredit;

			case ResultCases.PaymentFailed:
				return new ResultCases.CheckoutFailed();

			case ResultCases.PaymentPending:
				throw new NotSupportedException();

			default:
				throw new InvalidOperationException("Unexpected payment result.");
		}
	}
}
