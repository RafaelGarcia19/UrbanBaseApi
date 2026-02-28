using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;

namespace UrbanBase.Core.Interfaces
{
    public interface IReporteService
    {
        Task<PagedResult<PropiedadResponseDto>> PropiedadesPorTipo(PropiedadesPorTipoRequestDto request);
        Task<PagedResult<PropiedadResponseDto>> PropiedadesMayorPrecio(PropiedadesMayorPrecioRequestDto request);
    }
}
