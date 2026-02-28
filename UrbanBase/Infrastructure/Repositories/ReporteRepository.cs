using Microsoft.Data.SqlClient;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Interfaces;
using UrbanBase.Infrastructure.Persistence;

namespace UrbanBase.Infrastructure.Repositories
{
    public class ReporteRepository : BaseRepository, IReporteRepository
    {
        public ReporteRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<PagedResult<PropiedadResponseDto>> PropiedadesPorTipoAsync(PropiedadesPorTipoRequestDto request)
        {
            var items      = new List<PropiedadResponseDto>();
            var totalCount = 0;

            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("rpt.sp_pro_por_tipo", connection);

            command.Parameters.AddWithValue("@TipoPropiedadFiltro",
                string.IsNullOrWhiteSpace(request.TipoPropiedadFiltro)
                    ? DBNull.Value
                    : request.TipoPropiedadFiltro);
            command.Parameters.AddWithValue("@Page",     request.Page);
            command.Parameters.AddWithValue("@PageSize", request.PageSize);
            command.Parameters.AddWithValue("@SortBy",   request.SortBy);
            command.Parameters.AddWithValue("@SortDir",  request.SortDir.ToUpper());

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (totalCount == 0)
                    totalCount = Convert.ToInt32(reader["totalCount"]);

                items.Add(MapToDto(reader));
            }

            return PagedResult<PropiedadResponseDto>.Create(items, totalCount, request.Page, request.PageSize);
        }

        public async Task<PagedResult<PropiedadResponseDto>> PropiedadesMayorPrecioAsync(PropiedadesMayorPrecioRequestDto request)
        {
            var items      = new List<PropiedadResponseDto>();
            var totalCount = 0;

            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("rpt.sp_pro_mayor_precio", connection);

            command.Parameters.AddWithValue("@Page",     request.Page);
            command.Parameters.AddWithValue("@PageSize", request.PageSize);
            command.Parameters.AddWithValue("@SortBy",   request.SortBy);
            command.Parameters.AddWithValue("@SortDir",  request.SortDir.ToUpper());

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (totalCount == 0)
                    totalCount = Convert.ToInt32(reader["totalCount"]);

                items.Add(MapToDto(reader));
            }

            return PagedResult<PropiedadResponseDto>.Create(items, totalCount, request.Page, request.PageSize);
        }

        private static PropiedadResponseDto MapToDto(SqlDataReader reader) => new()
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
