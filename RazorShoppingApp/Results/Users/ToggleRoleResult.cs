namespace RazorShoppingApp.Results.Users;



/// <summary>
/// Represents the possible outcomes of toggling a user's administrator role.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.UserPromoted"/> — The user was successfully
///         granted the administrator role.
///     </item>
///     <item>
///         <see cref="ResultCases.UserDemoted"/> — The user's administrator
///         role was successfully removed.
///     </item>
///     <item>
///         <see cref="ResultCases.UserNotFound"/> — The target user does not
///         exist in the database.
///     </item>
///     <item>
///         <see cref="ResultCases.CannotModifySelf"/> — The operation was rejected
///         to prevent administrators from modifying their own role.
///     </item>
///     <item>
///         <see cref="ResultCases.IdentityOperationFailed"/> — Identity failed to update
///         the user's role. Contains the underlying Identity errors.
///     </item>
/// </list>
/// </remarks>
public readonly union ToggleRoleResult(
    ResultCases.UserPromoted,
    ResultCases.UserDemoted,
    ResultCases.UserNotFound,
    ResultCases.CannotModifySelf,
    ResultCases.IdentityOperationFailed);
