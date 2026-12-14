using RazorShoppingApp.Enums;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Payment;

namespace RazorShoppingApp.Services.Payments;

public interface IPaymentProvider
{
	PaymentMethod Method { get; }
	Task<PaymentResult> ProcessPaymentAsync(Payment payment);
}
