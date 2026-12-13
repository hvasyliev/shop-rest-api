using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Models;
using System.Data;

namespace ShopApi.Endpoints;

public static class SalesEndpoints
{
    public static void MapSalesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sales")
            .WithTags("Sales");

        group.MapGet("", GetAllSales);
        group.MapPost("", CreateSale);
        group.MapGet("/max-checks", GetMaxProducerChecks);
    }

    private static async Task<IResult> GetAllSales(Database db)
    {
        var sales = new List<Sale>();

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT SALE_ID, CHECK_NO, GOOD_ID, DATE_SALE, QUANTITY
            FROM dbo.Sales
            ORDER BY SALE_ID;
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            sales.Add(new Sale
            {
                SaleId = reader.GetInt32(0),
                CheckNo = reader.GetInt32(1),
                GoodId = reader.GetInt32(2),
                DateSale = reader.GetFieldValue<DateOnly>(3),
                Quantity = reader.IsDBNull(4) ? null : reader.GetInt32(4)
            });
        }

        return Results.Ok(sales);
    }

    private static async Task<IResult> CreateSale(
        CreateSaleRequest request, Database db)
    {
        try
        {
            using var connection = db.CreateConnection();

            await connection.OpenAsync();

            using var command = new SqlCommand(
                "dbo.usr_ins_sale", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@GoodId", SqlDbType.Int).Value = request.GoodId;

            command.Parameters.Add(
                "@Check_no", SqlDbType.Int).Value = request.CheckNo;

            command.Parameters.Add(
                "@Quantity", SqlDbType.Int).Value = request.Quantity;

            await command.ExecuteNonQueryAsync();

            return Results.Ok(new
            {
                message = "Sale procedure executed."
            });
        }
        catch (SqlException ex) when (ex.Number == 50003)
        {
            return Results.BadRequest(new
            {
                errorNumber = ex.Number,
                message = ex.Message
            });
        }
        catch (SqlException ex) when (ex.Number == 50004)
        {
            return Results.NotFound(new
            {
                errorNumber = ex.Number,
                message = ex.Message
            });
        }
    }

    private static async Task<IResult> GetMaxProducerChecks(
        string producer, Database db)
    {
        if (string.IsNullOrWhiteSpace(producer)
            || producer.Length > 20)
        {
            return Results.BadRequest(new
            {
                message = "Invalid producer name."
            });
        }

        var checks = new List<MaxProducerCheck>();

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
        SELECT CHECK_NO, MESSAGE
        FROM dbo.GetMaxProducerChecks(@producer)
        ORDER BY CHECK_NO;
        """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@producer", SqlDbType.VarChar, 20).Value = producer;

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            checks.Add(new MaxProducerCheck
            {
                CheckNo = reader.IsDBNull(0) ? null : reader.GetInt32(0),
                Message = reader.IsDBNull(1) ? null : reader.GetString(1)
            });
        }

        return Results.Ok(checks);
    }
}