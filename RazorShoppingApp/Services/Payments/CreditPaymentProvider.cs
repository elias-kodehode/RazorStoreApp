using RazorShoppingApp.Enums;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Payment;

namespace RazorShoppingApp.Services.Payments;

public class CreditPaymentProvider : IPaymentProvider
{
	public PaymentMethod Method => PaymentMethod.Credit;

	public Task<PaymentResult> ProcessPaymentAsync(Order order)
	{
		var user = order.User;
		var total = order.CalculateTotal();

		if(user.Credit < total)
			return Task.FromResult<PaymentResult>(new ResultCases.InsufficientCredit(total, user.Credit));

		user.Credit -= total;
		return Task.FromResult<PaymentResult>(new ResultCases.PaymentSuccess());
	}
}
