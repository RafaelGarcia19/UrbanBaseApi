using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UrbanBase.Application.DTOS;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Interfaces;

namespace UrbanBase.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class PropiedadesController : ControllerBase
    {
        private readonly IPropiedadService _service;

        public PropiedadesController(IPropiedadService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Post([FromBody] PropiedadRequestDto request)
        {
            var id = await _service.RegistrarPropiedad(request);
            return StatusCode(StatusCodes.Status201Created,
                ApiResponse<object>.Ok(new { id }, "Propiedad creada exitosamente."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<PropiedadResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.ListarPropiedades();
            return Ok(ApiResponse<IEnumerable<PropiedadResponseDto>>.Ok(result));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<PropiedadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var propiedad = await _service.ObtenerPropiedad(id);

            if (propiedad == null)
                return NotFound(ApiResponse<object>.Fail($"Propiedad con ID {id} no encontrada."));

            return Ok(ApiResponse<PropiedadResponseDto>.Ok(propiedad));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Put(int id, [FromBody] PropiedadRequestDto request)
        {
            await _service.ActualizarPropiedad(id, request);
            return Ok(ApiResponse<object>.Ok(new { id }, "Propiedad actualizada exitosamente."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.EliminarPropiedad(id);
            return NoContent();
        }
    }
}