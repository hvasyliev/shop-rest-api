using Microsoft.Data.SqlClient;

namespace ShopApi.Data;

public class Database
{
    private readonly string _connectionString;

    public Database(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("ShopDatabase")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}