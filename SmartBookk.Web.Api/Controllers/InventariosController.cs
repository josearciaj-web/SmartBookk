using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/inventarios")]
    [Authorize]
    public class InventariosController : ControllerBase
    {
        private readonly InventarioService _inventarioService;

        public InventariosController(InventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet("{lote}")]
        [ProducesResponseType(typeof(ApiResponse<List<InventarioResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerPorLote(string lote)
        {
            var resultado = await _inventarioService.ObtenerInventarioPorLoteAsync(lote);
            return Ok(ApiResponse<List<InventarioResponseDto>>.SuccessResponse(resultado));
        }

        [HttpGet("stock/{lote}/{libroId}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerStockDisponible(string lote, int libroId)
        {
            var resultado = await _inventarioService.ObtenerStockDisponibleAsync(lote, libroId);
            return Ok(ApiResponse<int>.SuccessResponse(resultado, $"Stock disponible: {resultado} unidades"));
        }
    }
}