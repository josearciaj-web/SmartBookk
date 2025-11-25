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
    [Route("api/libros")]
    [Authorize]
    public class LibrosController : ControllerBase
    {
        private readonly LibroService _libroService;

        public LibrosController(LibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LibroResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Crear([FromBody] LibroRequestDto request)
        {
            var resultado = await _libroService.CrearAsync(request);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = resultado.Id },
                ApiResponse<LibroResponseDto>.SuccessResponse(resultado, "Libro registrado exitosamente")
            );
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<LibroResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var resultado = await _libroService.ObtenerPorIdAsync(id);
            return Ok(ApiResponse<LibroResponseDto>.SuccessResponse(resultado));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<LibroResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos(
            [FromQuery] string? nombre = null,
            [FromQuery] string? nivel = null,
            [FromQuery] int? tipo = null,
            [FromQuery] string? editorial = null,
            [FromQuery] int? edicion = null)
        {
            var resultado = await _libroService.ObtenerTodosAsync(nombre, nivel, tipo, editorial, edicion);
            return Ok(ApiResponse<List<LibroResponseDto>>.SuccessResponse(resultado));
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<LibroResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Actualizar(int id, [FromBody] LibroRequestDto request)
        {
            var resultado = await _libroService.ActualizarAsync(id, request);
            return Ok(ApiResponse<LibroResponseDto>.SuccessResponse(resultado, "Libro actualizado exitosamente"));
        }
    }
}