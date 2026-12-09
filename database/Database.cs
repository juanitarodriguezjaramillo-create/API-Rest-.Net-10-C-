using Npgsql;

namespace JobsApi.Data;

public class Database
{
    private readonly string _connectionString;

    public Database(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'Default'.");
    }

    public NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}