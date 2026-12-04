namespace RazorShoppingApp.Results.Users;
/// <summary>
/// Represents the possible outcomes of adding credit to a user's account.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.CreditAdded"/> — Credit was successfully
///         added to the user's account. Contains the amount added and
///         the user's new total balance.
///     </item>
///     <item>
///         <see cref="ResultCases.UserNotFound"/> — The target user
///         does not exist in the database.
///     </item>
///     <item>
///         <see cref="ResultCases.InvalidCreditAmount"/> — The requested
///         credit amount is zero or negative. Contains the rejected amount.
///     </item>
///     <item>
///         <see cref="ResultCases.IdentityOperationFailed"/> — Identity
///         failed to persist the updated user balance. Contains the
///         underlying Identity errors.
///     </item>
/// </list>
/// </remarks>
/// <seealso cref="ResultCases"/>
public readonly union AddCreditResult(
    ResultCases.CreditAdded,
    ResultCases.UserNotFound,
    ResultCases.InvalidCreditAmount,
    ResultCases.IdentityOperationFailed
    );