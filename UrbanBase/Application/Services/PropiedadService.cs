using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using UrbanBase.Application.DTOS;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.Application.Services
{
    public class PropiedadService : IPropiedadService
    {
        private readonly IPropiedadRepository _repository;
        private readonly ILogger<PropiedadService> _logger;
        private readonly IMemoryCache _cache;

        public PropiedadService(
            IPropiedadRepository repository,
            ILogger<PropiedadService> logger,
            IMemoryCache cache)
        {
            _repository = repository;
            _logger     = logger;
            _cache      = cache;
        }

        public async Task<int> RegistrarPropiedad(PropiedadRequestDto request)
        {
            _logger.LogInformation("Registrando propiedad. Titulo: {Titulo}", request.Titulo);

            if (request.PrecioBase > 500000)
                throw new BusinessRuleException("El precio no puede exceder los $500,000.");

            var entidad = new Propiedad
            {
                Titulo       = request.Titulo,
                CodigoTipo   = request.CodigoTipo,
                PrecioBase   = request.PrecioBase,
                Area         = request.Area,
                CodigoAgente = request.CodigoAgente
            };

            var id = await _repository.CrearAsync(entidad);
            _cache.Remove(CacheKeys.PropiedadesAll);
            _logger.LogInformation("Propiedad registrada con ID: {Id}", id);
            return id;
        }

        public async Task<IEnumerable<PropiedadResponseDto>> ListarPropiedades()
        {
            if (_cache.TryGetValue(CacheKeys.PropiedadesAll, out IEnumerable<PropiedadResponseDto>? cached))
            {
                _logger.LogInformation("Listando propiedades desde caché.");
                return cached!;
            }

            _logger.LogInformation("Listando todas las propiedades desde base de datos.");
            var result = await _repository.ObtenerTodasAsync();
            _cache.Set(CacheKeys.PropiedadesAll, result, TimeSpan.FromMinutes(5));
            return result;
        }

        public async Task<PropiedadResponseDto?> ObtenerPropiedad(int id)
        {
            _logger.LogInformation("Obteniendo propiedad. ID: {Id}", id);
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task ActualizarPropiedad(int id, PropiedadRequestDto request)
        {
            _logger.LogInformation("Actualizando propiedad. ID: {Id}", id);

            if (request.PrecioBase > 500000)
                throw new BusinessRuleException("El precio no puede exceder los $500,000.");

            var existe = await _repository.ObtenerPorIdAsync(id);
            if (existe == null)
                throw new NotFoundException($"Propiedad con ID {id} no encontrada.");

            var entidad = new Propiedad
            {
                Titulo       = request.Titulo,
                CodigoTipo   = request.CodigoTipo,
                PrecioBase   = request.PrecioBase,
                Area         = request.Area,
                CodigoAgente = request.CodigoAgente
            };

            await _repository.ActualizarAsync(id, entidad);
            _cache.Remove(CacheKeys.PropiedadesAll);
            _logger.LogInformation("Propiedad actualizada. ID: {Id}", id);
        }

        public async Task EliminarPropiedad(int id)
        {
            _logger.LogInformation("Eliminando propiedad. ID: {Id}", id);

            var existe = await _repository.ObtenerPorIdAsync(id);
            if (existe == null)
                throw new NotFoundException($"Propiedad con ID {id} no encontrada.");

            await _repository.EliminarAsync(id);
            _cache.Remove(CacheKeys.PropiedadesAll);
            _logger.LogInformation("Propiedad eliminada. ID: {Id}", id);
        }
    }
}
