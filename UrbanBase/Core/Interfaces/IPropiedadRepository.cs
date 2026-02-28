using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;

namespace UrbanBase.Core.Interfaces
{
    public interface IPropiedadRepository
    {
        Task<int> CrearAsync(Propiedad propiedad);
        Task<IEnumerable<PropiedadResponseDto>> ObtenerTodasAsync();
        Task<PropiedadResponseDto?> ObtenerPorIdAsync(int id);
        Task ActualizarAsync(int id, Propiedad propiedad);
        Task EliminarAsync(int id);
    }
}