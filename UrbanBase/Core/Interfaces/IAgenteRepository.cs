using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;

namespace UrbanBase.Core.Interfaces
{
    public interface IAgenteRepository
    {
        Task<int> CrearAsync(Agente agente);

        Task<IEnumerable<AgenteResponseDto>> ObtenerTodosAsync();

        Task<AgenteResponseDto?> ObtenerPorIdAsync(int id);

        Task ActualizarAsync(int id, Agente agente);

        Task DesactivarAsync(int id);
    }
}
