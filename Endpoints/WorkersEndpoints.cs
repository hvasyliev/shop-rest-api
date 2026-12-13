using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Endpoints;

public static class WorkersEndpoints
{
    public static void MapWorkersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/workers")
            .WithTags("Workers");

        group.MapGet("", GetAllWorkers);
    }

    private static async Task<IResult> GetAllWorkers(Database db)
    {
        var workers = new List<Worker>();

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT WORKER_ID, NAME, ADDRESS, DEPT_ID, INFORMATION
            FROM dbo.Workers
            ORDER BY WORKER_ID;
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            workers.Add(new Worker
            {
                WorkerId = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Address = reader.IsDBNull(2) ? null : reader.GetString(2),
                DeptId = reader.IsDBNull(3) ? null : reader.GetDecimal(3),
                Information = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }

        return Results.Ok(workers);
    }
}