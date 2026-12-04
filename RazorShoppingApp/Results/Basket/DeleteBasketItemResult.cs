namespace RazorShoppingApp.Results.Basket;

/// <summary>
/// Represents the possible outcomes of removing an item
/// from a user's basket.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.BasketItemDeleted"/> — The item was
///         successfully removed from the basket.
///     </item>
///     <item>
///         <see cref="ResultCases.BasketItemNotFound"/> — The requested item
///         does not exist, belongs to another user, or belongs
///         to an expired basket.
///     </item>
/// </list>
/// </remarks>
public readonly union DeleteBasketItemResult(
    ResultCases.BasketItemDeleted,
    ResultCases.BasketItemNotFound);
