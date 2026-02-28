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

public class AgenteServiceTests
{
    private readonly Mock<IAgenteRepository> _repoMock;
    private readonly Mock<IMemoryCache>      _cacheMock;
    private readonly Mock<ICacheEntry>       _cacheEntryMock;
    private readonly AgenteService           _service;

    public AgenteServiceTests()
    {
        _repoMock       = new Mock<IAgenteRepository>();
        _cacheMock      = new Mock<IMemoryCache>();
        _cacheEntryMock = new Mock<ICacheEntry>();

        _cacheEntryMock.SetupGet(e => e.ExpirationTokens)
                       .Returns(new List<Microsoft.Extensions.Primitives.IChangeToken>());
        _cacheEntryMock.SetupGet(e => e.PostEvictionCallbacks)
                       .Returns(new List<PostEvictionCallbackRegistration>());
        _cacheMock.Setup(c => c.CreateEntry(It.IsAny<object>()))
                  .Returns(_cacheEntryMock.Object);

        _service = new AgenteService(
            _repoMock.Object,
            NullLogger<AgenteService>.Instance,
            _cacheMock.Object);
    }

    [Fact]
    public async Task RegistrarAgente_DatosValidos_RetornaId()
    {
        // Arrange
        var request = new AgenteRequestDto { Nombre = "Juan López", Email = "juan@mail.com" };
        _repoMock.Setup(r => r.CrearAsync(It.IsAny<Agente>())).ReturnsAsync(10);

        // Act
        var id = await _service.RegistrarAgente(request);

        // Assert
        Assert.Equal(10, id);
    }

    [Fact]
    public async Task RegistrarAgente_DatosValidos_InvalidaCache()
    {
        // Arrange
        var request = new AgenteRequestDto { Nombre = "Ana", Email = "ana@mail.com" };
        _repoMock.Setup(r => r.CrearAsync(It.IsAny<Agente>())).ReturnsAsync(2);

        // Act
        await _service.RegistrarAgente(request);

        // Assert
        _cacheMock.Verify(c => c.Remove(CacheKeys.AgentesAll), Times.Once);
    }

    [Fact]
    public async Task ListarAgentes_SinCache_ConsultaRepositorio()
    {
        // Arrange — cache miss
        object? outVal = null;
        _cacheMock.Setup(c => c.TryGetValue(CacheKeys.AgentesAll, out outVal)).Returns(false);

        var lista = new List<AgenteResponseDto>
        {
            new() { Codigo = 1, Nombre = "Pedro", Email = "pedro@mail.com", Activo = true }
        };
        _repoMock.Setup(r => r.ObtenerTodosAsync()).ReturnsAsync(lista);

        // Act
        var result = await _service.ListarAgentes();

        // Assert
        Assert.Single(result);
        _repoMock.Verify(r => r.ObtenerTodosAsync(), Times.Once);
    }

    [Fact]
    public async Task ListarAgentes_ConCache_NoConsultaRepositorio()
    {
        // Arrange — cache hit
        var cached = new List<AgenteResponseDto>
        {
            new() { Codigo = 3, Nombre = "Marta" }
        };
        object? boxed = (IEnumerable<AgenteResponseDto>)cached;
        _cacheMock.Setup(c => c.TryGetValue(CacheKeys.AgentesAll, out boxed)).Returns(true);

        // Act
        var result = await _service.ListarAgentes();

        // Assert
        Assert.Single(result);
        _repoMock.Verify(r => r.ObtenerTodosAsync(), Times.Never);
    }

    [Fact]
    public async Task ObtenerAgente_IdValido_RetornaDto()
    {
        // Arrange
        var dto = new AgenteResponseDto { Codigo = 5, Nombre = "Luis", Email = "luis@mail.com" };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(5)).ReturnsAsync(dto);

        // Act
        var result = await _service.ObtenerAgente(5);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Luis", result.Nombre);
    }

    [Fact]
    public async Task ObtenerAgente_IdInexistente_LanzaNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(99)).ReturnsAsync((AgenteResponseDto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.ObtenerAgente(99));
    }

    [Fact]
    public async Task ActualizarAgente_IdInexistente_LanzaNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(20)).ReturnsAsync((AgenteResponseDto?)null);
        var request = new AgenteRequestDto { Nombre = "X", Email = "x@x.com" };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.ActualizarAgente(20, request));
    }

    [Fact]
    public async Task ActualizarAgente_DatosValidos_LlamaRepositorioYLimpiaCache()
    {
        // Arrange
        var existente = new AgenteResponseDto { Codigo = 6, Nombre = "Viejo" };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(6)).ReturnsAsync(existente);
        _repoMock.Setup(r => r.ActualizarAsync(It.IsAny<int>(), It.IsAny<Agente>()))
                 .Returns(Task.CompletedTask);

        var request = new AgenteRequestDto { Nombre = "Nuevo", Email = "nuevo@mail.com" };

        // Act
        await _service.ActualizarAgente(6, request);

        // Assert
        _repoMock.Verify(r => r.ActualizarAsync(6, It.IsAny<Agente>()), Times.Once);
        _cacheMock.Verify(c => c.Remove(CacheKeys.AgentesAll), Times.Once);
    }

    [Fact]
    public async Task DesactivarAgente_IdInexistente_LanzaNotFoundException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorIdAsync(50)).ReturnsAsync((AgenteResponseDto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DesactivarAgente(50));
    }

    [Fact]
    public async Task DesactivarAgente_IdValido_LlamaRepositorioYLimpiaCache()
    {
        // Arrange
        var existente = new AgenteResponseDto { Codigo = 7, Activo = true };
        _repoMock.Setup(r => r.ObtenerPorIdAsync(7)).ReturnsAsync(existente);
        _repoMock.Setup(r => r.DesactivarAsync(7)).Returns(Task.CompletedTask);

        // Act
        await _service.DesactivarAgente(7);

        // Assert
        _repoMock.Verify(r => r.DesactivarAsync(7), Times.Once);
        _cacheMock.Verify(c => c.Remove(CacheKeys.AgentesAll), Times.Once);
    }
}
