using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.Application.Services
{
    public class AgenteService : IAgenteService
    {
        private readonly IAgenteRepository _repository;
        private readonly ILogger<AgenteService> _logger;
        private readonly IMemoryCache _cache;

        public AgenteService(
            IAgenteRepository repository,
            ILogger<AgenteService> logger,
            IMemoryCache cache)
        {
            _repository = repository;
            _logger     = logger;
            _cache      = cache;
        }

        public async Task<int> RegistrarAgente(AgenteRequestDto request)
        {
            _logger.LogInformation("Registrando agente. Email: {Email}", request.Email);

            var agente = new Agente { Nombre = request.Nombre, Email = request.Email };
            var id = await _repository.CrearAsync(agente);

            _cache.Remove(CacheKeys.AgentesAll);
            _logger.LogInformation("Agente registrado con ID: {Id}", id);
            return id;
        }

        public async Task<IEnumerable<AgenteResponseDto>> ListarAgentes()
        {
            if (_cache.TryGetValue(CacheKeys.AgentesAll, out IEnumerable<AgenteResponseDto>? cached))
            {
                _logger.LogInformation("Listando agentes desde caché.");
                return cached!;
            }

            _logger.LogInformation("Listando todos los agentes desde base de datos.");
            var result = await _repository.ObtenerTodosAsync();
            _cache.Set(CacheKeys.AgentesAll, result, TimeSpan.FromMinutes(5));
            return result;
        }

        public async Task<AgenteResponseDto> ObtenerAgente(int id)
        {
            _logger.LogInformation("Obteniendo agente. ID: {Id}", id);

            var agente = await _repository.ObtenerPorIdAsync(id);
            if (agente == null)
                throw new NotFoundException($"Agente con ID {id} no encontrado.");

            return agente;
        }

        public async Task ActualizarAgente(int id, AgenteRequestDto request)
        {
            _logger.LogInformation("Actualizando agente. ID: {Id}", id);

            var existe = await _repository.ObtenerPorIdAsync(id);
            if (existe == null)
                throw new NotFoundException($"Agente con ID {id} no encontrado.");

            var agente = new Agente { Nombre = request.Nombre, Email = request.Email };
            await _repository.ActualizarAsync(id, agente);

            _cache.Remove(CacheKeys.AgentesAll);
            _logger.LogInformation("Agente actualizado. ID: {Id}", id);
        }

        public async Task DesactivarAgente(int id)
        {
            _logger.LogInformation("Desactivando agente. ID: {Id}", id);

            var existe = await _repository.ObtenerPorIdAsync(id);
            if (existe == null)
                throw new NotFoundException($"Agente con ID {id} no encontrado.");

            await _repository.DesactivarAsync(id);

            _cache.Remove(CacheKeys.AgentesAll);
            _logger.LogInformation("Agente desactivado. ID: {Id}", id);
        }
    }
}
