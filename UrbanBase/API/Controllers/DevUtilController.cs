using Microsoft.AspNetCore.Mvc;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.API.Controllers
{
    [ApiController]
    [Route("api/v1/dev")]
    public class DevUtilController : ControllerBase
    {
        private readonly IWebHostEnvironment  _env;
        private readonly IUsuarioRepository   _usuarioRepo;

        // Mapeo fijo: los roles definidos en bus.rol_roles
        private static readonly Dictionary<string, int> RolCodigos = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Admin", 1 },
            { "User",  2 }
        };

        public DevUtilController(IWebHostEnvironment env, IUsuarioRepository usuarioRepo)
        {
            _env         = env;
            _usuarioRepo = usuarioRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] DevRegisterDto request)
        {
            if (!_env.IsDevelopment())
                return NotFound();

            if (!RolCodigos.TryGetValue(request.Rol, out var codigoRol))
                return BadRequest(new { error = $"Rol inválido '{request.Rol}'. Valores válidos: Admin, User." });

            var existente = await _usuarioRepo.ObtenerPorEmailAsync(request.Email);
            if (existente != null)
                return Conflict(new { error = $"El email '{request.Email}' ya está registrado." });

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
            var id   = await _usuarioRepo.RegistrarAsync(request.Email, hash, codigoRol);

            return StatusCode(StatusCodes.Status201Created, new
            {
                id,
                email = request.Email,
                rol   = request.Rol,
                nota  = "Usuario creado. Este endpoint solo existe en Development."
            });
        }

        [HttpGet("hash")]
        public IActionResult GenerarHash([FromQuery] string password)
        {
            if (!_env.IsDevelopment())
                return NotFound();

            if (string.IsNullOrWhiteSpace(password))
                return BadRequest(new { error = "El parámetro 'password' es requerido." });

            var hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
            return Ok(new { password, hash });
        }
    }

    public class DevRegisterDto
    {
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol      { get; set; } = string.Empty; // "Admin" | "User"
    }
}
