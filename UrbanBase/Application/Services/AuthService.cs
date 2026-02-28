using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using UrbanBase.Application.DTOS;
using UrbanBase.Core.Exceptions;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _configuration     = configuration;
            _logger            = logger;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            _logger.LogInformation("Intento de login para el email: {Email}", request.Email);

            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(request.Email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
            {
                _logger.LogWarning("Login fallido para: {Email}", request.Email);
                throw new UnauthorizedException("Credenciales inválidas.");
            }

            var expiracion = DateTime.UtcNow.AddMinutes(
                _configuration.GetValue<int>("JwtSettings:ExpirationMinutes"));

            var token = GenerarToken(usuario.Codigo, usuario.Email, usuario.Rol, expiracion);

            _logger.LogInformation("Login exitoso. Email: {Email}, Rol: {Rol}", usuario.Email, usuario.Rol);

            return new LoginResponseDto
            {
                Token      = token,
                Email      = usuario.Email,
                Rol        = usuario.Rol,
                Expiracion = expiracion
            };
        }

        private string GenerarToken(int userId, string email, string rol, DateTime expiracion)
        {
            var secret = _configuration["JwtSettings:Secret"]
                ?? throw new InvalidOperationException("JwtSettings:Secret no configurado.");

            var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,   userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role,               rol),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer:             _configuration["JwtSettings:Issuer"],
                audience:           _configuration["JwtSettings:Audience"],
                claims:             claims,
                expires:            expiracion,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
