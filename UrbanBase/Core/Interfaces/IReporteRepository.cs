using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;

namespace UrbanBase.Core.Interfaces
{
    public interface IReporteRepository
    {
        Task<PagedResult<PropiedadResponseDto>> PropiedadesPorTipoAsync(PropiedadesPorTipoRequestDto request);

        Task<PagedResult<PropiedadResponseDto>> PropiedadesMayorPrecioAsync(PropiedadesMayorPrecioRequestDto request);
    }
}
