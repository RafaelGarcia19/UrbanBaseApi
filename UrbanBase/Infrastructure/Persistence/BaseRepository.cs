using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace UrbanBase.Infrastructure.Persistence
{
    public abstract class BaseRepository
    {
        private readonly string _connectionString;

        protected BaseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("ConnectionString 'DefaultConnection' no encontrada.");
        }

        protected async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
            return connection;
        }

        protected SqlCommand CreateStoredProcedureCommand(string spName, SqlConnection connection)
        {
            return new SqlCommand(spName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
        }
    }
}