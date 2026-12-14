namespace RazorShoppingApp.Results.Orders;
/// <summary>
/// Represents the possible outcomes of a checkout operation.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.CheckoutSuccess"/> — The payment was completed,
///         the order was created, and the basket was removed.
///         Contains the newly created order.
///     </item>
///     <item>
///         <see cref="ResultCases.CheckoutFailed"/> — The payment could not
///         be completed. No order was created, and the basket was preserved.
///     </item>
///     <item>
///         <see cref="ResultCases.InsufficientCredit"/> — The user does not have
///         enough account credit to complete the purchase. Contains both
///         the required and available credit.
///     </item>
///     <item>
///         <see cref="ResultCases.EmptyBasket"/> — The basket exists but contains
///         no items to purchase.
///     </item>
///     <item>
///         <see cref="ResultCases.BasketNotFound"/> — The user does not have
///         an active basket, either because it does not exist
///         or because it has expired.
///     </item>
/// </list>
/// </remarks>
public readonly union CheckoutResult
(
	ResultCases.CheckoutSuccess,
	ResultCases.CheckoutFailed,
	ResultCases.InsufficientCredit,
	ResultCases.EmptyBasket,
	ResultCases.BasketNotFound
);