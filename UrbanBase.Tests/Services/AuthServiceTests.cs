using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Services;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;
using Xunit;

namespace UrbanBase.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _repoMock;
    private readonly IConfiguration           _config;
    private readonly AuthService              _service;

    // Hash pre-generado para "Password123!" — se calcula en el constructor
    private readonly string _passwordHash;

    public AuthServiceTests()
    {
        _repoMock     = new Mock<IUsuarioRepository>();
        _passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        var configValues = new Dictionary<string, string?>
        {
            ["JwtSettings:Secret"]            = "TestSecretKey_MustBe32CharsOrMore!!",
            ["JwtSettings:ExpirationMinutes"] = "60",
            ["JwtSettings:Issuer"]            = "UrbanBase",
            ["JwtSettings:Audience"]          = "UrbanBaseClient"
        };
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        _service = new AuthService(
            _repoMock.Object,
            _config,
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task LoginAsync_UsuarioNoExiste_LanzaUnauthorizedException()
    {
        // Arrange
        _repoMock.Setup(r => r.ObtenerPorEmailAsync("noexiste@mail.com"))
                 .ReturnsAsync((Usuario?)null);

        var request = new LoginRequestDto { Email = "noexiste@mail.com", Password = "cualquier" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _service.LoginAsync(request));
    }

    [Fact]
    public async Task LoginAsync_PasswordIncorrecta_LanzaUnauthorizedException()
    {
        // Arrange
        var usuario = new Usuario
        {
            Codigo       = 1,
            Email        = "admin@test.com",
            PasswordHash = _passwordHash,
            Rol          = "Admin"
        };
        _repoMock.Setup(r => r.ObtenerPorEmailAsync("admin@test.com")).ReturnsAsync(usuario);

        var request = new LoginRequestDto { Email = "admin@test.com", Password = "ClaveIncorrecta!" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _service.LoginAsync(request));
    }

    [Fact]
    public async Task LoginAsync_CredencialesValidas_RetornaTokenValido()
    {
        // Arrange
        var usuario = new Usuario
        {
            Codigo       = 1,
            Email        = "admin@test.com",
            PasswordHash = _passwordHash,
            Rol          = "Admin"
        };
        _repoMock.Setup(r => r.ObtenerPorEmailAsync("admin@test.com")).ReturnsAsync(usuario);

        var request = new LoginRequestDto { Email = "admin@test.com", Password = "Password123!" };

        // Act
        var response = await _service.LoginAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.NotEmpty(response.Token);
        Assert.Equal("admin@test.com", response.Email);
        Assert.Equal("Admin", response.Rol);
        Assert.True(response.Expiracion > DateTime.UtcNow);
    }
}
