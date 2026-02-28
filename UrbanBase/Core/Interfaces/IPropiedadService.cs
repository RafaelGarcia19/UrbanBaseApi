using UrbanBase.Application.DTOS;

namespace UrbanBase.Core.Interfaces
{
    public interface IPropiedadService
    {
        Task<int> RegistrarPropiedad(PropiedadRequestDto request);
        Task<IEnumerable<PropiedadResponseDto>> ListarPropiedades();
        Task<PropiedadResponseDto?> ObtenerPropiedad(int id);
        Task ActualizarPropiedad(int id, PropiedadRequestDto request);
        Task EliminarPropiedad(int id);
    }
}
