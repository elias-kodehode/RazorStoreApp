namespace RazorShoppingApp.Results;

public record QuantityUpdated;

public readonly union UpdateQuantityResult(
    InvalidQuantity,
    BasketItemNotFound,
    QuantityUpdated);