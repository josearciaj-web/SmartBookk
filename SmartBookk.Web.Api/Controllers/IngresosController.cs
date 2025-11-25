using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/ingresos")]
    [Authorize]
    public class IngresosController : ControllerBase
    {
        private readonly IngresoService _ingresoService;

        public IngresosController(IngresoService ingresoService)
        {
            _ingresoService = ingresoService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<IngresoResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Crear([FromBody] IngresoRequestDto request)
        {
            var resultado = await _ingresoService.CrearAsync(request);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = resultado.Id },
                ApiResponse<IngresoResponseDto>.SuccessResponse(
                    resultado,
                    $"Ingreso registrado exitosamente. Lote generado: {resultado.Lote}"
                )
            );
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<IngresoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var resultado = await _ingresoService.ObtenerPorIdAsync(id);
            return Ok(ApiResponse<IngresoResponseDto>.SuccessResponse(resultado));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<IngresoResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos(
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null,
            [FromQuery] string? lote = null,
            [FromQuery] int? libroId = null)
        {
            var resultado = await _ingresoService.ObtenerTodosAsync(desde, hasta, lote, libroId);
            return Ok(ApiResponse<List<IngresoResponseDto>>.SuccessResponse(resultado));
        }
    }
}