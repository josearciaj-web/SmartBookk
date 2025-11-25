using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Crear([FromBody] ClienteRequestDto request)
        {
            var resultado = await _clienteService.CrearAsync(request);
            return CreatedAtAction(
                nameof(ObtenerPorIdentificacion),
                new { identificacion = resultado.Identificacion },
                ApiResponse<ClienteResponseDto>.SuccessResponse(resultado, "Cliente creado exitosamente")
            );
        }

        [HttpGet("{identificacion}")]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorIdentificacion(string identificacion)
        {
            var resultado = await _clienteService.ObtenerPorIdentificacionAsync(identificacion);
            return Ok(ApiResponse<ClienteResponseDto>.SuccessResponse(resultado));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ClienteResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos([FromQuery] string? nombres = null)
        {
            var resultado = await _clienteService.ObtenerTodosAsync(nombres);
            return Ok(ApiResponse<List<ClienteResponseDto>>.SuccessResponse(resultado));
        }

        [HttpPut("{identificacion}")]
        [ProducesResponseType(typeof(ApiResponse<ClienteResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Actualizar(string identificacion, [FromBody] ClienteRequestDto request)
        {
            var resultado = await _clienteService.ActualizarAsync(identificacion, request);
            return Ok(ApiResponse<ClienteResponseDto>.SuccessResponse(resultado, "Cliente actualizado exitosamente"));
        }
    }
}
