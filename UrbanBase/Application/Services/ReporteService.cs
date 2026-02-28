using Microsoft.Extensions.Logging;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.Application.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _repository;
        private readonly ILogger<ReporteService> _logger;

        public ReporteService(IReporteRepository repository, ILogger<ReporteService> logger)
        {
            _repository = repository;
            _logger     = logger;
        }

        public async Task<PagedResult<PropiedadResponseDto>> PropiedadesPorTipo(PropiedadesPorTipoRequestDto request)
        {
            _logger.LogInformation(
                "Reporte propiedades-por-tipo. Filtro: {Filtro}, Página: {Page}, Tamaño: {PageSize}",
                request.TipoPropiedadFiltro ?? "todos", request.Page, request.PageSize);

            var result = await _repository.PropiedadesPorTipoAsync(request);

            _logger.LogInformation(
                "Reporte propiedades-por-tipo. Total registros: {Total}", result.TotalCount);

            return result;
        }

        public async Task<PagedResult<PropiedadResponseDto>> PropiedadesMayorPrecio(PropiedadesMayorPrecioRequestDto request)
        {
            _logger.LogInformation(
                "Reporte propiedades-mayor-precio. Página: {Page}, Tamaño: {PageSize}, Orden: {SortDir}",
                request.Page, request.PageSize, request.SortDir);

            var result = await _repository.PropiedadesMayorPrecioAsync(request);

            _logger.LogInformation(
                "Reporte propiedades-mayor-precio. Total registros: {Total}", result.TotalCount);

            return result;
        }
    }
}
