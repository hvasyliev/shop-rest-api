using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Models;
using System.Data;

namespace ShopApi.Endpoints;

public static class DepartmentsEndpoints
{
    public static void MapDepartmentsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/departments")
            .WithTags("Departments");

        group.MapGet("", GetAllDepartments);
        group.MapPost("", CreateDepartment);
        group.MapPatch("/{id:int}/prices", DecreasePrices);
    }

    private static async Task<IResult> GetAllDepartments(Database db)
    {
        var departments = new List<Department>();

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        const string sql = """
            SELECT DEPT_ID, NAME, INFO
            FROM dbo.Departments
            ORDER BY DEPT_ID;
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            departments.Add(new Department
            {
                DeptId = reader.GetDecimal(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Info = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }

        return Results.Ok(departments);
    }

    private static async Task<IResult> CreateDepartment(
        CreateDepartmentRequest request, Database db)
    {
        if (string.IsNullOrWhiteSpace(request.Name)
            || request.Name.Length > 20
            || request.Info?.Length > 40)
        {
            return Results.BadRequest(new
            {
                message = "Invalid department data."
            });
        }

        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        using var command = new SqlCommand(
            "dbo.usp_insert_depd", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(
            "@new_name", SqlDbType.VarChar, 20).Value = request.Name;

        command.Parameters.Add(
            "@new_info", SqlDbType.VarChar, 40).Value =
                (object?)request.Info ?? DBNull.Value;

        await command.ExecuteNonQueryAsync();

        return Results.StatusCode(StatusCodes.Status201Created);
    }

    private static async Task<IResult> DecreasePrices(
        int id, DecreasePricesRequest request, Database db)
    {
        try
        {
            using var connection = db.CreateConnection();

            await connection.OpenAsync();

            using var command = new SqlCommand(
                "dbo.DecreaseDepartmentPrices", connection);

            command.CommandType = CommandType.StoredProcedure;

            var deptIdParameter = command.Parameters.Add(
                "@DeptId", SqlDbType.Decimal);

            deptIdParameter.Precision = 4;
            deptIdParameter.Scale = 0;
            deptIdParameter.Value = id;

            var discountParameter = command.Parameters.Add(
                "@Discount", SqlDbType.Decimal);

            discountParameter.Precision = 5;
            discountParameter.Scale = 2;
            discountParameter.Value = request.Discount;

            await command.ExecuteNonQueryAsync();

            return Results.Ok(new
            {
                message = "Price reduction procedure executed."
            });
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            return Results.BadRequest(new
            {
                errorNumber = ex.Number,
                message = ex.Message
            });
        }
        catch (SqlException ex) when (ex.Number == 50002)
        {
            return Results.NotFound(new
            {
                errorNumber = ex.Number,
                message = ex.Message
            });
        }
    }
}