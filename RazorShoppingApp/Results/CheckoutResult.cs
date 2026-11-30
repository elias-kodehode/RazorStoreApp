using RazorShoppingApp.Models;

namespace RazorShoppingApp.Results;


public record CheckoutSuccess(Order Order);
public record InsufficientCredit(decimal Required, decimal Available);
public record EmptyBasket;
public record BasketNotFound;

public readonly union CheckoutResult
(
    CheckoutSuccess,
    InsufficientCredit,
    EmptyBasket,
    BasketNotFound
);