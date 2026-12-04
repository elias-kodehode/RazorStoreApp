namespace RazorShoppingApp.Results.Products;

/// <summary>
/// Represents the possible outcomes of deleting a product.
/// </summary>
/// <remarks>
/// Possible outcomes:
/// <list type="bullet">
///     <item>
///         <see cref="ResultCases.ProductDeleted"/> — The product was
///         successfully deleted from the database.
///     </item>
///     <item>
///         <see cref="ResultCases.ProductNotFound"/> — The requested product
///         does not exist in the database.
///     </item>
///     <item>
///         <see cref="ResultCases.ProductUsedInOrders"/> — The product cannot
///         be deleted because it is referenced by existing orders.
///         This protects historical order data and referential integrity.
///     </item>
/// </list>
/// </remarks>
public readonly union DeleteProductResult(
    ResultCases.ProductDeleted,
    ResultCases.ProductNotFound,
    ResultCases.ProductUsedInOrders
    );
