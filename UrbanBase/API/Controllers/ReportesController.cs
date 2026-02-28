using FluentValidation;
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
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _service;
        private readonly IValidator<PropiedadesPorTipoRequestDto> _validatorPorTipo;
        private readonly IValidator<PropiedadesMayorPrecioRequestDto> _validatorMayorPrecio;

        public ReportesController(
            IReporteService service,
            IValidator<PropiedadesPorTipoRequestDto> validatorPorTipo,
            IValidator<PropiedadesMayorPrecioRequestDto> validatorMayorPrecio)
        {
            _service              = service;
            _validatorPorTipo     = validatorPorTipo;
            _validatorMayorPrecio = validatorMayorPrecio;
        }

        /// <summary>
        /// Reporte paginado de propiedades agrupado por tipo.
        /// Permite filtrar por nombre de tipo (Casa, Apartamento, etc.) y ordenar por título, precio o área.
        /// </summary>
        /// <param name="request">Filtros y parámetros de paginación via query string.</param>
        [HttpGet("propiedades-por-tipo")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<PropiedadResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PropiedadesPorTipo([FromQuery] PropiedadesPorTipoRequestDto request)
        {
            var validation = await _validatorPorTipo.ValidateAsync(request);
            if (!validation.IsValid)
            {
                var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<object>.Fail("Parámetros de consulta inválidos.", errors));
            }

            var result = await _service.PropiedadesPorTipo(request);
            return Ok(ApiResponse<PagedResult<PropiedadResponseDto>>.Ok(result));
        }

        /// <summary>
        /// Reporte paginado de propiedades ordenadas por mayor precio.
        /// Permite cambiar la columna y dirección de ordenamiento.
        /// </summary>
        /// <param name="request">Parámetros de paginación via query string.</param>
        [HttpGet("propiedades-mayor-precio")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<PropiedadResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PropiedadesMayorPrecio([FromQuery] PropiedadesMayorPrecioRequestDto request)
        {
            var validation = await _validatorMayorPrecio.ValidateAsync(request);
            if (!validation.IsValid)
            {
                var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<object>.Fail("Parámetros de consulta inválidos.", errors));
            }

            var result = await _service.PropiedadesMayorPrecio(request);
            return Ok(ApiResponse<PagedResult<PropiedadResponseDto>>.Ok(result));
        }
    }
}
