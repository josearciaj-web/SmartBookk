using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Response
{
    public class VentaResponseDto
    {
        public int Id { get; set; }
        public string NumeroReciboPago { get; set; }
        public DateTime Fecha { get; set; }
        public ClienteResponseDto Cliente { get; set; }
        public UsuarioResponseDto Usuario { get; set; }
        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaResponseDto> Detalles { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
