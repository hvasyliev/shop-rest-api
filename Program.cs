using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<Database>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Shop API v1");
    });
}

app.UseHttpsRedirection();

app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        status = "OK",
        message = "Shop API is running"
    });
})
.WithTags("System");

app.MapGet("/api/health/database", async (Database db) =>
{
    try
    {
        using var connection = db.CreateConnection();

        await connection.OpenAsync();

        using var command = new SqlCommand(
            "SELECT DB_NAME();", connection);

        var databaseName = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            status = "OK",
            database = databaseName
        });
    }
    catch (SqlException ex)
    {
        app.Logger.LogError(ex, "Database connection failed");

        return Results.Problem(
            detail: "Unable to connect to the database.",
            statusCode: 503);
    }
})
.WithTags("System");

app.MapGoodsEndpoints();
app.MapDepartmentsEndpoints();
app.MapWorkersEndpoints();
app.MapSalesEndpoints();

app.Run();