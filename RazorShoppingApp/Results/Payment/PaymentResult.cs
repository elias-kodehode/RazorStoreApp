namespace RazorShoppingApp.Results.Payment;
/// <summary>
/// Represents the possible outcomes of processing a payment.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.PaymentSuccess"/> — The payment was
///         successfully completed.
///     </item>
///     <item>
///         <see cref="ResultCases.PaymentPending"/> — The payment has been
///         initiated but is awaiting confirmation from the payment provider.
///     </item>
///     <item>
///         <see cref="ResultCases.PaymentFailed"/> — The payment could not
///         be completed.
///     </item>
///     <item>
///         <see cref="ResultCases.InsufficientCredit"/> — The user does not
///         have enough account credit to complete the payment.
///         Contains both the required and available credit.
///     </item>
/// </list>
/// </remarks>
public readonly union PaymentResult(
	ResultCases.PaymentSuccess,
	ResultCases.PaymentPending,
	ResultCases.PaymentFailed,
	ResultCases.InsufficientCredit);