using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Services;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Interfaces;
using Xunit;

namespace UrbanBase.Tests.Services;

public class ReporteServiceTests
{
    private readonly Mock<IReporteRepository> _repoMock;
    private readonly ReporteService           _service;

    public ReporteServiceTests()
    {
        _repoMock = new Mock<IReporteRepository>();
        _service  = new ReporteService(
            _repoMock.Object,
            NullLogger<ReporteService>.Instance);
    }

    [Fact]
    public async Task PropiedadesPorTipo_LlamaRepositorioYRetornaResultado()
    {
        // Arrange
        var request = new PropiedadesPorTipoRequestDto
        {
            TipoPropiedadFiltro = "CASA",
            Page                = 1,
            PageSize            = 5,
            SortBy              = "precio",
            SortDir             = "asc"
        };

        var items = new List<PropiedadResponseDto>
        {
            new() { Codigo = 1, Titulo = "Casa Bella", TipoNombre = "CASA", PrecioBase = 80_000m, Area = 120m, CodigoAgente = 1 },
            new() { Codigo = 2, Titulo = "Casa Verde", TipoNombre = "CASA", PrecioBase = 95_000m, Area = 100m, CodigoAgente = 2 }
        };
        var pagedResult = PagedResult<PropiedadResponseDto>.Create(items, totalCount: 2, page: 1, pageSize: 5);

        _repoMock.Setup(r => r.PropiedadesPorTipoAsync(request)).ReturnsAsync(pagedResult);

        // Act
        var result = await _service.PropiedadesPorTipo(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count());
        _repoMock.Verify(r => r.PropiedadesPorTipoAsync(request), Times.Once);
    }

    [Fact]
    public async Task PropiedadesMayorPrecio_LlamaRepositorioYRetornaResultado()
    {
        // Arrange
        var request = new PropiedadesMayorPrecioRequestDto
        {
            Page     = 1,
            PageSize = 10,
            SortDir  = "desc"
        };

        var items = new List<PropiedadResponseDto>
        {
            new() { Codigo = 3, Titulo = "Penthouse", TipoNombre = "APTO", PrecioBase = 499_000m, Area = 300m, CodigoAgente = 1 }
        };
        var pagedResult = PagedResult<PropiedadResponseDto>.Create(items, totalCount: 1, page: 1, pageSize: 10);

        _repoMock.Setup(r => r.PropiedadesMayorPrecioAsync(request)).ReturnsAsync(pagedResult);

        // Act
        var result = await _service.PropiedadesMayorPrecio(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.False(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
        _repoMock.Verify(r => r.PropiedadesMayorPrecioAsync(request), Times.Once);
    }
}
