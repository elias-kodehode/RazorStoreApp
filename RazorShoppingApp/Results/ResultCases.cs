using System.Numerics;
using Microsoft.AspNetCore.Identity;
using RazorShoppingApp.Models;


public static class ResultCases
{
	//Generic
	public sealed record InvalidAmount<T>(T Amount) where T : INumber<T>;
	public sealed record IdentityOperationFailed(IEnumerable<IdentityError> Errors);

	public sealed record CheckoutSuccess(Order Order);
	public sealed record CheckoutFailed();
	public sealed record InsufficientCredit(decimal Required, decimal Available);
	public sealed record CreditAdded(decimal Added, decimal TotalBalance);
	public sealed record InvalidCreditAmount(decimal Amount);
	//public sealed record CreditUpdateFailed(IEnumerable<IdentityError> Errors);

	public sealed record ProductAdded;
	public sealed record InvalidQuantity(int Quantity);
	public sealed record QuantityUpdated;
	public sealed record BasketItemDeleted;
	public sealed record BasketItemNotFound;
	public sealed record BasketNotFound;
	public sealed record EmptyBasket;

	// Products
	public sealed record ProductNotFound;
	public sealed record ProductDeleted;
	public sealed record ProductUsedInOrders;

	// Users
	public sealed record UserNotFound;
	public sealed record CannotModifySelf;
	public sealed record UserPromoted;
	public sealed record UserDemoted;
	//public sealed record RoleUpdateFailed(IEnumerable<IdentityError> Errors);

	//Payment
	public sealed record PaymentSuccess;
	public sealed record PaymentPending;
	public sealed record PaymentFailed;
}
