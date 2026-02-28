using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UrbanBase.Application;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Services;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;
using Xunit;

namespace UrbanBase.Tests.Services;

public class PropiedadServiceTests
{
    private readonly Mock<IPropiedadRepository> _repoMock;
    private readonly Mock<IMemoryCache>         _cacheMock;
    private readonly Mock<ICacheEntry>          _cacheEntryMock;
    private readonly PropiedadService           _service;

    public PropiedadServiceTests()
    {
        _repoMock       = new Mock<IPropiedadRepository>();
        _cacheMock      = new Mock<IMemoryCache>();
        _cacheEntryMock = new Mock<ICacheEntry>();

        _cacheEntryMock.SetupGet(e => e.ExpirationTokens)
                       .Returns(new List<Microsoft.Extensions.Primitives.IChangeToken>());
        _cacheEntryMock.SetupGet(e => e.PostEvictionCallbacks)
                       .Returns(new List<PostEvictionCallbackRegistration>());
        _cacheMock.Setup(c => c.CreateEntry(It.IsAny<object>()))
                  .Returns(_cacheEntryMock.Object);

        _service = new PropiedadService(
            _repoMock.Object,
            NullLogger<PropiedadService>.Instance,
            _cacheMock.Object);
    }

    [Fact]
    public async Task RegistrarPropiedad_PrecioMayor500k_LanzaBusinessRuleException()
    {
        // Arrange
        var request = new PropiedadRequestDto { PrecioBase = 600_000m };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.RegistrarPropiedad(request));
    }

    [Fact]
    public async Task RegistrarPropiedad_DatosValidos_RetornaId()
    {
        // Arrange
        var request = new PropiedadRequestDto
        {
            Titulo       = "Casa Lomas",
            CodigoTipo   = 1,
            PrecioBase   = 150_000m,
            Area         = 200m,
            CodigoAgente = 1
        };
        _repoMock.Setup(r => r.CrearAsync(It.IsAny<Propiedad>())).ReturnsAsync(42);

        // Act
        var id = await _service.RegistrarPropiedad(request);

        // Assert
        Assert.Equal(42, id);
    }

    [Fact]
    public async Task RegistrarPropiedad_DatosValidos_InvalidaCache()
    {
        // Arrange
        var request = new PropiedadRequestDto { Titulo = "T", CodigoTipo = 0, PrecioBase = 100m, Area = 50m, CodigoAgente = 1 };
        _repoMock.Setup(r => r.CrearAsync(It.IsAny<Propiedad>())).ReturnsAsync(1);

        // Act
        await _service.RegistrarPropiedad(request);

        // Assert
        _cacheMock.Verify(c => c.Remove(CacheKeys.PropiedadesAll), Times.Once);
    }

    [Fact]
    public async Task ListarPropiedades_SinCache_ConsultaRepositorio()
    {
        // Arrange — cache miss
        object? outVal = null;
        _cacheMock.Setup(c => c.TryGetValue(CacheKeys.PropiedadesAll, out outVal)).Returns(false);

        var lista = new List<PropiedadResponseDto>
        {
            new() { Codigo = 1, Titulo = "Casa", TipoNombre = "CASA", PrecioBase = 100_000m, Area = 80m, CodigoAgente = 1 }
        };
        _repoMock.Setup(r => r.ObtenerTodasAsync()).ReturnsAsync(lista);

        // Act
        var result = await _service.ListarPropiedades();

        // Assert
        Assert.Single(result);
        _repoMock.Verify(r => r.ObtenerTodasAsync(), Times.Once);
    }

    [Fact]
    public async Task ListarPropiedades_ConCache_NoConsultaRepositorio()
    {
        // Arrange — cache hit
        var cached = new List<PropiedadResponseDto>
        {
            new() { Codigo = 5, Titulo = "Depto" }
        };
        object? boxed = (IEnumerable<PropiedadResponseDto>)cached;
        _cacheMock.Setup(c => c.TryGetValue(CacheKeys.PropiedadesAll, out boxed)).Returns(true);

        // Act
        var result = await _service.ListarPropiedades();

        // Assert
        Assert.Single(result);
        _repoMock.Verify(r => r.ObtenerTodasAsync(), Times.Never);
    }

    [Fact]
    public async Task ObtenerPropiedad_IdValido_RetornaDto()
    {
        // Arrange
        var dto = new PropiedadResponseDto { Codigo = 3, Titulo = "Villa" };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(3)).ReturnsAsync(dto);

        // Act
        var result = await _service.ObtenerPropiedad(3);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Villa", result!.Titulo);
    }

    [Fact]
    public async Task ObtenerPropiedad_IdInexistente_RetornaNull()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(99)).ReturnsAsync((PropiedadResponseDto?)null);

        // Act
        var result = await _service.ObtenerPropiedad(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ActualizarPropiedad_PrecioMayor500k_LanzaBusinessRuleException()
    {
        // Arrange
        var request = new PropiedadRequestDto { PrecioBase = 999_999m };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.ActualizarPropiedad(1, request));
    }

    [Fact]
    public async Task ActualizarPropiedad_IdInexistente_LanzaNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(7)).ReturnsAsync((PropiedadResponseDto?)null);
        var request = new PropiedadRequestDto { PrecioBase = 100m };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.ActualizarPropiedad(7, request));
    }

    [Fact]
    public async Task ActualizarPropiedad_DatosValidos_LlamaRepositorio()
    {
        // Arrange
        var existente = new PropiedadResponseDto { Codigo = 2, Titulo = "Casa" };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(2)).ReturnsAsync(existente);
        _repoMock.Setup(r => r.ActualizarAsync(It.IsAny<int>(), It.IsAny<Propiedad>()))
                 .Returns(Task.CompletedTask);

        var request = new PropiedadRequestDto
        {
            Titulo = "Casa Actualizada", CodigoTipo = 1,
            PrecioBase = 200_000m, Area = 150m, CodigoAgente = 1
        };

        // Act
        await _service.ActualizarPropiedad(2, request);

        // Assert
        _repoMock.Verify(r => r.ActualizarAsync(2, It.IsAny<Propiedad>()), Times.Once);
        _cacheMock.Verify(c => c.Remove(CacheKeys.PropiedadesAll), Times.Once);
    }

    [Fact]
    public async Task EliminarPropiedad_IdInexistente_LanzaNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(10)).ReturnsAsync((PropiedadResponseDto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.EliminarPropiedad(10));
    }

    [Fact]
    public async Task EliminarPropiedad_IdValido_LlamaRepositorioYLimpiaCache()
    {
        // Arrange
        var existente = new PropiedadResponseDto { Codigo = 4 };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(4)).ReturnsAsync(existente);
        _repoMock.Setup(r => r.EliminarAsync(4)).Returns(Task.CompletedTask);

        // Act
        await _service.EliminarPropiedad(4);

        // Assert
        _repoMock.Verify(r => r.EliminarAsync(4), Times.Once);
        _cacheMock.Verify(c => c.Remove(CacheKeys.PropiedadesAll), Times.Once);
    }
}
