using Dapper;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Models;
using System.Data.Common;

namespace RazorShoppingApp.Data.Repositories;

public class OrderRepository(AppDbContext db)
{
    private DbConnection Connection => db.Database.GetDbConnection();

    public async Task<OrderStatistics> GetOrderStatisticsAsync()
    {
        const string sql = """
            SELECT
                COUNT(DISTINCT o.Id) AS TotalOrders,
                COALESCE(SUM (oi.Quantity * oi.UnitPrice),0) AS TotalSales,
                COALESCE(SUM (oi.Quantity),0) as TotalItemsSold
            FROM Orders AS o
            LEFT JOIN OrderItems AS oi
                ON o.Id = oi.OrderId
            """;

        return await Connection.QuerySingleAsync<OrderStatistics>(sql);
    }
}
