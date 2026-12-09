using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace RazorShoppingApp.Data.Repositories;

public class BasketRepository(AppDbContext db)
{
    private DbConnection Connection => db.Database.GetDbConnection();

    public async Task<int> GetTotalQuantityAsync(string userId)
    {
        const string sql = """
            SELECT COALESCE(SUM(bi.Quantity), 0)
            FROM Baskets AS b
            INNER JOIN BasketItems as bi
                ON b.Id = bi.BasketId
            WHERE b.UserId = @UserId 
                AND b.ExpiresAt > @Now
            """;

        return await Connection.QuerySingleAsync<int>(sql, new
        {
            UserId = userId,
            Now = DateTime.UtcNow
        });
    }
}
