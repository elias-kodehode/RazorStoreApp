using RazorShoppingApp.Enums;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Payment;

namespace RazorShoppingApp.Services.Payments;

public class CreditPaymentProvider : IPaymentProvider
{
	public PaymentMethod Method => PaymentMethod.Credit;

	public Task<PaymentResult> ProcessPaymentAsync(Payment payment)
	{
		var user = payment.Order.User;
		var total = payment.Amount;

		if(user.Credit < total)
			return Task.FromResult<PaymentResult>(new ResultCases.InsufficientCredit(total, user.Credit));

		user.Credit -= total;
		return Task.FromResult<PaymentResult>(new ResultCases.PaymentSuccess());
	}
}
