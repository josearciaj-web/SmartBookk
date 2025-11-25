using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

      
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UsuarioResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Crear([FromBody] UsuarioRequestDto request)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var rol = int.Parse(User.FindFirst(ClaimTypes.Role)?.Value ?? "2");

            var resultado = await _usuarioService.CrearAsync(request, usuarioId, rol);

            return CreatedAtAction(
                nameof(ObtenerTodos),
                new { },
                ApiResponse<UsuarioResponseDto>.SuccessResponse(resultado, "Usuario creado exitosamente. Se ha enviado un correo de verificación.")
            );
        }

       
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<UsuarioResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerTodos(
            [FromQuery] string? nombres = null,
            [FromQuery] int? rol = null)
        {
            var resultado = await _usuarioService.ObtenerTodosAsync(nombres, rol);
            return Ok(ApiResponse<List<UsuarioResponseDto>>.SuccessResponse(resultado));
        }

       
        [HttpPut]
        [Authorize(Roles = "1")]
        [ProducesResponseType(typeof(ApiResponse<UsuarioResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarUsuarioRequestDto request)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var rol = int.Parse(User.FindFirst(ClaimTypes.Role)?.Value ?? "1");

            var resultado = await _usuarioService.ActualizarAsync(request, usuarioId, rol);
            return Ok(ApiResponse<UsuarioResponseDto>.SuccessResponse(resultado, "Usuario actualizado exitosamente"));
        }
    }
}