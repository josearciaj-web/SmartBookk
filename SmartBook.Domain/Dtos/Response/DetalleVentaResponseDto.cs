using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Response
{
    public class DetalleVentaResponseDto
    {
        public int Id { get; set; }
        public LibroResponseDto Libro { get; set; }
        public string Lote { get; set; }
        public int Unidades { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
