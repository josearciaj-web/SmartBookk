using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/ventas")]
    [Authorize]
    public class VentasController : ControllerBase
    {
        private readonly VentaService _ventaService;

        public VentasController(VentaService ventaService)
        {
            _ventaService = ventaService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VentaResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Crear([FromBody] VentaRequestDto request)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            if (usuarioId == 0)
            {
                return Unauthorized(ApiResponse<VentaResponseDto>.ErrorResponse("Usuario no autenticado"));
            }

            var resultado = await _ventaService.CrearAsync(request, usuarioId);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = resultado.Id },
                ApiResponse<VentaResponseDto>.SuccessResponse(
                    resultado,
                    "Venta registrada exitosamente. Se ha enviado un comprobante al cliente por correo electrónico."
                )
            );
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<VentaResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var resultado = await _ventaService.ObtenerPorIdAsync(id);
            return Ok(ApiResponse<VentaResponseDto>.SuccessResponse(resultado));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<VentaResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos(
            [FromQuery] DateTime? desde = null,
            [FromQuery] DateTime? hasta = null,
            [FromQuery] string? clienteIdentificacion = null,
            [FromQuery] int? libroId = null)
        {
            var resultado = await _ventaService.ObtenerTodosAsync(desde, hasta, clienteIdentificacion, libroId);
            return Ok(ApiResponse<List<VentaResponseDto>>.SuccessResponse(resultado));
        }
    }
}