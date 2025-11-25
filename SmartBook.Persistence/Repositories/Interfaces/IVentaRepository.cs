using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface IVentaRepository
    {
        Task<int> CrearAsync(Venta venta);
        Task<bool> CrearDetalleAsync(DetalleVenta detalle);
        Task<Venta> ObtenerPorIdAsync(int id);
        Task<List<Venta>> ObtenerTodosAsync(DateTime? desde = null, DateTime? hasta = null, string clienteIdentificacion = null, int? libroId = null);
        Task<List<DetalleVenta>> ObtenerDetallesPorVentaIdAsync(int ventaId);
    }
}
