namespace RazorShoppingApp.Results.Basket;


/// <summary>
/// Represents the possible outcomes of updating the quantity
/// of an existing basket item.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.InvalidQuantity"/> — The requested quantity
///         is less than one. Contains the rejected quantity.
///     </item>
///     <item>
///         <see cref="ResultCases.BasketItemNotFound"/> — The requested item
///         does not exist, belongs to another user, or belongs
///         to an expired basket.
///     </item>
///     <item>
///         <see cref="ResultCases.QuantityUpdated"/> — The item's quantity
///         was successfully updated and the basket's expiration
///         time was refreshed.
///     </item>
/// </list>
/// </remarks>
public readonly union UpdateQuantityResult(
    ResultCases.InvalidQuantity,
    ResultCases.BasketItemNotFound,
    ResultCases.QuantityUpdated);