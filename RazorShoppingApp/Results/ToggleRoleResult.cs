using Microsoft.AspNetCore.Identity;

namespace RazorShoppingApp.Results;

public record UserPromoted;
public record UserDemoted;
public record UserNotFound;
public record CannotModifySelf;
public record RoleUpdateFailed(IEnumerable<IdentityError> Errors);

public readonly union ToggleRoleResult(
    UserPromoted,
    UserDemoted,
    UserNotFound,
    CannotModifySelf,
    RoleUpdateFailed);
