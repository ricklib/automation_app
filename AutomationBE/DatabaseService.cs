using System;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace AutomationBE;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string must be provided", nameof(connectionString));
        _connectionString = connectionString;
    }

    public async Task<string?> GetServerTimeAsync()
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT NOW()";

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString();
    }
}
