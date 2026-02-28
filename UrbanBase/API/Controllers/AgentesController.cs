using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class AgentesController : ControllerBase
    {
        private readonly IAgenteService _service;

        public AgentesController(IAgenteService service)
        {
            _service = service;
        }

        /// <summary>Registra un nuevo agente. Solo Admin.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Post([FromBody] AgenteRequestDto request)
        {
            var id = await _service.RegistrarAgente(request);
            return StatusCode(StatusCodes.Status201Created,
                ApiResponse<object>.Ok(new { id }, "Agente creado exitosamente."));
        }

        /// <summary>Retorna todos los agentes (activos e inactivos).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AgenteResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.ListarAgentes();
            return Ok(ApiResponse<IEnumerable<AgenteResponseDto>>.Ok(result));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AgenteResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var agente = await _service.ObtenerAgente(id);
            return Ok(ApiResponse<AgenteResponseDto>.Ok(agente));
        }

        /// <summary>Actualiza nombre y email de un agente. Solo Admin.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Put(int id, [FromBody] AgenteRequestDto request)
        {
            await _service.ActualizarAgente(id, request);
            return Ok(ApiResponse<object>.Ok(new { id }, "Agente actualizado exitosamente."));
        }

        /// <summary>
        /// Desactiva un agente (soft-delete). Solo Admin.
        /// El agente no se elimina físicamente para preservar el historial de propiedades.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DesactivarAgente(id);
            return NoContent();
        }
    }
}
