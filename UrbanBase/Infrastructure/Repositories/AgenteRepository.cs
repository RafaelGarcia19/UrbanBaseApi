using Microsoft.Data.SqlClient;
using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;
using UrbanBase.Infrastructure.Persistence;

namespace UrbanBase.Infrastructure.Repositories
{
    public class AgenteRepository : BaseRepository, IAgenteRepository
    {
        public AgenteRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<int> CrearAsync(Agente agente)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_agt_insertar", connection);

            command.Parameters.AddWithValue("@agt_nombre", agente.Nombre);
            command.Parameters.AddWithValue("@agt_email",  agente.Email);

            try
            {
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new BusinessRuleException(ex.Message);
            }
        }

        public async Task<IEnumerable<AgenteResponseDto>> ObtenerTodosAsync()
        {
            var lista = new List<AgenteResponseDto>();
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_agt_listar", connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(MapToDto(reader));

            return lista;
        }

        public async Task<AgenteResponseDto?> ObtenerPorIdAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_agt_obtener_por_id", connection);
            command.Parameters.AddWithValue("@agt_codigo", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync()) return MapToDto(reader);

            return null;
        }

        public async Task ActualizarAsync(int id, Agente agente)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_agt_actualizar", connection);

            command.Parameters.AddWithValue("@agt_codigo", id);
            command.Parameters.AddWithValue("@agt_nombre", agente.Nombre);
            command.Parameters.AddWithValue("@agt_email",  agente.Email);

            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new BusinessRuleException(ex.Message);
            }
        }

        public async Task DesactivarAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_agt_desactivar", connection);
            command.Parameters.AddWithValue("@agt_codigo", id);

            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new BusinessRuleException(ex.Message);
            }
        }

        private static AgenteResponseDto MapToDto(SqlDataReader reader) => new()
        {
            Codigo        = (int)reader["agt_codigo"],
            Nombre        = reader["agt_nombre"].ToString()!,
            Email         = reader["agt_email"].ToString()!,
            Activo        = (bool)reader["agt_activo"],
            FechaCreacion = (DateTime)reader["agt_fechacreacion"]
        };
    }
}
