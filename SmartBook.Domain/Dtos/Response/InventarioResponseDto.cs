using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Response
{
    public class InventarioResponseDto
    {
        public string Lote { get; set; }
        public LibroResponseDto Libro { get; set; }
        public int UnidadesIngresadas { get; set; }
        public int UnidadesVendidas { get; set; }
        public int UnidadesDisponibles { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}
