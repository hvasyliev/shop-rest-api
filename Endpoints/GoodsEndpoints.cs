using System.Data;
using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Endpoints;

public static class GoodsEndpoints
{
    public static void MapGoodsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/goods")
            .WithTags("Goods");

        group.MapGet("", GetAllGoods);
        group.MapGet("/{id:int}", GetGoodById);
        group.MapGet("/count-below-average", GetCountBelowAverage);
        group.MapGet("/count-below-price", GetCountBelowPrice);
    }

    private static async Task<IResult> GetAllGoods(Database db)
    {
        var goods = new List<Good>();

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT GOOD_ID, NAME, PRICE, QUANTITY,
                   PRODUCER, DEPT_ID, DESCRIPTION
            FROM dbo.Goods
            ORDER BY GOOD_ID;
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            goods.Add(new Good
            {
                GoodId = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Price = reader.IsDBNull(2) ? null : reader.GetDouble(2),
                Quantity = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                Producer = reader.IsDBNull(4) ? null : reader.GetString(4),
                DeptId = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                Description = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }

        return Results.Ok(goods);
    }

    private static async Task<IResult> GetGoodById(int id, Database db)
    {
        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT
                g.GOOD_ID,
                g.NAME,
                g.PRICE,
                g.QUANTITY,
                g.PRODUCER,
                g.DESCRIPTION,
                d.DEPT_ID,
                d.NAME AS DEPT_NAME,
                d.INFO AS DEPT_INFO
            FROM dbo.Goods AS g
            LEFT JOIN dbo.Departments AS d
                ON g.DEPT_ID = d.DEPT_ID
            WHERE g.GOOD_ID = @id;

            SELECT
                SALE_ID,
                CHECK_NO,
                GOOD_ID,
                DATE_SALE,
                QUANTITY
            FROM dbo.Sales
            WHERE GOOD_ID = @id
            ORDER BY SALE_ID;
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return Results.NotFound(new
            {
                message = "Product not found."
            });
        }

        var good = new GoodDetails
        {
            GoodId = reader.GetInt32(0),
            Name = reader.IsDBNull(1) ? null : reader.GetString(1),
            Price = reader.IsDBNull(2) ? null : reader.GetDouble(2),
            Quantity = reader.IsDBNull(3) ? null : reader.GetInt32(3),
            Producer = reader.IsDBNull(4) ? null : reader.GetString(4),
            Description = reader.IsDBNull(5) ? null : reader.GetString(5)
        };

        if (!reader.IsDBNull(6))
        {
            good.Department = new Department
            {
                DeptId = reader.GetDecimal(6),
                Name = reader.IsDBNull(7) ? null : reader.GetString(7),
                Info = reader.IsDBNull(8) ? null : reader.GetString(8)
            };
        }

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            good.Sales.Add(new Sale
            {
                SaleId = reader.GetInt32(0),
                CheckNo = reader.GetInt32(1),
                GoodId = reader.GetInt32(2),
                DateSale = reader.GetFieldValue<DateOnly>(3),
                Quantity = reader.IsDBNull(4) ? null : reader.GetInt32(4)
            });
        }

        return Results.Ok(good);
    }

    private static async Task<IResult> GetCountBelowAverage(Database db)
    {
        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = "SELECT dbo.LESS_THAN_AVG();";

        using var command = new SqlCommand(sql, connection);

        var count = (int)(await command.ExecuteScalarAsync())!;

        return Results.Ok(new
        {
            count
        });
    }

    private static async Task<IResult> GetCountBelowPrice(
        decimal price, Database db)
    {
        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = "SELECT dbo.count_goods(@price);";

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@price", SqlDbType.Money).Value = price;

        var count = (int)(await command.ExecuteScalarAsync())!;

        return Results.Ok(new
        {
            count
        });
    }
}