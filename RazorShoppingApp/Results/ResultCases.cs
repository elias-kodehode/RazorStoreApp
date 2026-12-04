using Microsoft.AspNetCore.Identity;
using RazorShoppingApp.Models;


public static class ResultCases
{
    public sealed record CheckoutSuccess(Order Order);

    public sealed record InsufficientCredit(decimal Required, decimal Available);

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
    public sealed record RoleUpdateFailed(IEnumerable<IdentityError> Errors);
}
