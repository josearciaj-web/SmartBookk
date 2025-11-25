using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Response
{
    public class IngresoResponseDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Lote { get; set; }
        public LibroResponseDto Libro { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public decimal TotalCompra { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
