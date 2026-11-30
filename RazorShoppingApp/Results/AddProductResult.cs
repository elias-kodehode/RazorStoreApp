namespace RazorShoppingApp.Results;


public record ProductAdded;
public record ProductNotFound;
public record InvalidQuantity(int Quantity);

public readonly union AddProductResult(
    ProductAdded,
    ProductNotFound,
    InvalidQuantity);
