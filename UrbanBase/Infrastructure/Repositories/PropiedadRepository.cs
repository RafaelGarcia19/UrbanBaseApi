using Microsoft.Data.SqlClient;
using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;
using UrbanBase.Infrastructure.Persistence;

namespace UrbanBase.Infrastructure.Repositories
{
    public class PropiedadRepository : BaseRepository, IPropiedadRepository
    {
        public PropiedadRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<int> CrearAsync(Propiedad propiedad)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_pro_insertar", connection);

            command.Parameters.AddWithValue("@pro_titulo",     propiedad.Titulo);
            command.Parameters.AddWithValue("@pro_codtip",     propiedad.CodigoTipo);
            command.Parameters.AddWithValue("@pro_preciobase", propiedad.PrecioBase);
            command.Parameters.AddWithValue("@pro_area",       propiedad.Area);
            command.Parameters.AddWithValue("@pro_codagt",     propiedad.CodigoAgente);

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

        public async Task<IEnumerable<PropiedadResponseDto>> ObtenerTodasAsync()
        {
            var lista = new List<PropiedadResponseDto>();
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_pro_listar", connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                lista.Add(MapToDto(reader));

            return lista;
        }

        public async Task<PropiedadResponseDto?> ObtenerPorIdAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_pro_obtener_por_id", connection);
            command.Parameters.AddWithValue("@pro_codigo", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync()) return MapToDto(reader);

            return null;
        }

        public async Task ActualizarAsync(int id, Propiedad propiedad)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_pro_actualizar", connection);

            command.Parameters.AddWithValue("@pro_codigo",     id);
            command.Parameters.AddWithValue("@pro_titulo",     propiedad.Titulo);
            command.Parameters.AddWithValue("@pro_codtip",     propiedad.CodigoTipo);
            command.Parameters.AddWithValue("@pro_preciobase", propiedad.PrecioBase);
            command.Parameters.AddWithValue("@pro_area",       propiedad.Area);
            command.Parameters.AddWithValue("@pro_codagt",     propiedad.CodigoAgente);

            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new BusinessRuleException(ex.Message);
            }
        }

        public async Task EliminarAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("bus.sp_pro_eliminar", connection);
            command.Parameters.AddWithValue("@pro_codigo", id);

            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new BusinessRuleException(ex.Message);
            }
        }

        private PropiedadResponseDto MapToDto(SqlDataReader reader) => new()
        {
            Codigo       = (int)reader["pro_codigo"],
            Titulo       = reader["pro_titulo"].ToString()!,
            TipoNombre   = reader["tip_nombre"].ToString()!,
            PrecioBase   = (decimal)reader["pro_preciobase"],
            Area         = (decimal)reader["pro_area"],
            CodigoAgente = (int)reader["pro_codagt"]
        };
    }
}