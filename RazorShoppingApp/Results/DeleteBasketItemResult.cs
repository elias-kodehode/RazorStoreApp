namespace RazorShoppingApp.Results;


public record BasketItemDeleted;
public record BasketItemNotFound;
public readonly union DeleteBasketItemResult(BasketItemDeleted, BasketItemNotFound);
