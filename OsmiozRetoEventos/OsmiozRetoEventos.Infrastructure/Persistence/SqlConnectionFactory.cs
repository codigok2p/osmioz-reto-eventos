using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace OsmiozRetoEventos.Infrastructure.Persistence;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}

public class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}
