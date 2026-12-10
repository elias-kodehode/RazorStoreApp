using Dapper;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Common;
using RazorShoppingApp.Models;
using System.Data.Common;

namespace RazorShoppingApp.Data.Repositories;

public class ProductRepository(AppDbContext db)
{
    private DbConnection Connection => db.Database.GetDbConnection();

    public async Task<List<Product>> GetAllProductsAsync()
    {
        const string sql = """SELECT Id, Name, Description, Category,Price, ImageUrl FROM Products""";

        var products = await
            Connection
            .QueryAsync<Product>(sql);

        return [.. products];
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {

        const string sql = """
            SELECT Id, Name, Description, Category, Price, ImageUrl 
            FROM Products
            WHERE Id = @Id
            """;
        return await Connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<PagedResult<Product>> SearchProductsAsync(
        string? searchTerm = null,
        string? category = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        ProductSort sorting = ProductSort.Default,
        int page = 1,
        int pageSize = 12)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        string orderByClause = sorting switch
        {
            ProductSort.PriceAscending => "ORDER BY Price ASC, Id ASC",
            ProductSort.PriceDescending => "ORDER BY Price DESC, Id Asc",
            ProductSort.Default => "ORDER BY Id ASC",
            _ => throw new ArgumentOutOfRangeException(nameof(sorting))
        };

        const string whereClause = """
            WHERE 
                (Name LIKE @SearchTerm OR Description LIKE @SearchTerm)
                AND (@MinPrice IS NULL  OR Price >= @MinPrice)
                AND (@MaxPrice IS NULL OR Price <= @MaxPrice)
                AND (@Category IS NULL OR Category = @Category)
            """;

        string sql = $"""
            SELECT Id, Name, Description, Category, Price, ImageUrl
            FROM Products
            {whereClause}
            {orderByClause}
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*)
            FROM Products
            {whereClause};
            """;


        using var result = await Connection.QueryMultipleAsync(sql, new
        {
            SearchTerm = $"%{searchTerm?.Trim()}%",
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Offset = (page - 1L) * pageSize,
            PageSize = pageSize,
            Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim(),
        });



        List<Product> products = [.. await result.ReadAsync<Product>()];

        int totalCount = await result.ReadSingleAsync<int>();

        return new(products, totalCount, page, pageSize);
    }

    public async Task<List<CategorySummary>> GetCategoriesAsync()
    {
        const string sql = """
            SELECT 
                Category, COUNT(*) AS ProductCount
            FROM Products 
            GROUP BY Category
            ORDER BY Category;
            """;
        return [.. await Connection.QueryAsync<CategorySummary>(sql)];
    }

    public async Task<int> GetTotalProductCountAsync()
    {
        const string sql = "SELECT COUNT (*) FROM Products";
        return await Connection.QuerySingleAsync<int>(sql);
    }

}
