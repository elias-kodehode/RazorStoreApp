namespace RazorShoppingApp.Results.Basket;
/// <summary>
/// Represents the possible outcomes of adding a product to a user's basket.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.ProductAdded"/> — The product was successfully
///         added to the basket, or its existing quantity was increased.
///     </item>
///     <item>
///         <see cref="ResultCases.ProductNotFound"/> — The requested product does
///         not exist in the database.
///     </item>
///     <item>
///         <see cref="ResultCases.InvalidQuantity"/> — The requested quantity
///         is less than one. Contains the rejected quantity.
///     </item>
/// </list>
/// </remarks>
public readonly union AddProductResult(
    ResultCases.ProductAdded,
    ResultCases.ProductNotFound,
    ResultCases.InvalidQuantity);
