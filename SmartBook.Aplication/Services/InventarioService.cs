using AutoMapper;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class InventarioService
    {
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IMapper _mapper;

        public InventarioService(IInventarioRepository inventarioRepository, IMapper mapper)
        {
            _inventarioRepository = inventarioRepository;
            _mapper = mapper;
        }

        public async Task<List<InventarioResponseDto>> ObtenerInventarioPorLoteAsync(string lote)
        {
            var inventario = await _inventarioRepository.ObtenerInventarioPorLoteAsync(lote);

            if (inventario == null || !inventario.Any())
            {
                throw new NotFoundException($"No se encontró inventario para el lote {lote}");
            }

            var resultado = inventario.Select(item =>
            {
                // Asignar el Libro al Ingreso (viene de la query)
                item.ingreso.Libro = item.libro;

                // Mapear el Ingreso a InventarioResponseDto (AutoMapper mapeará Libro automáticamente)
                var dto = _mapper.Map<InventarioResponseDto>(item.ingreso);

                // Agregar las unidades vendidas y disponibles
                dto.UnidadesVendidas = item.unidadesVendidas;
                dto.UnidadesDisponibles = item.ingreso.Unidades - item.unidadesVendidas;

                return dto;
            }).ToList();

            return resultado;
        }

        public async Task<int> ObtenerStockDisponibleAsync(string lote, int libroId)
        {
            return await _inventarioRepository.ObtenerStockDisponiblePorLoteAsync(lote, libroId);
        }
    }
}