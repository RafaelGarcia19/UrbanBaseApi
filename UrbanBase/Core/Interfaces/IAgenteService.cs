using UrbanBase.Application.DTOS;

namespace UrbanBase.Core.Interfaces
{
    public interface IAgenteService
    {
        Task<int> RegistrarAgente(AgenteRequestDto request);
        Task<IEnumerable<AgenteResponseDto>> ListarAgentes();
        Task<AgenteResponseDto> ObtenerAgente(int id);
        Task ActualizarAgente(int id, AgenteRequestDto request);
        Task DesactivarAgente(int id);
    }
}
