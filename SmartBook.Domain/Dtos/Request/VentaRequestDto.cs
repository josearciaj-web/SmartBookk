using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class VentaRequestDto
    {
        [Required(ErrorMessage = "El número de recibo de pago es requerido")]
        public string NumeroReciboPago { get; set; }

        [Required(ErrorMessage = "La identificación del cliente es requerida")]
        public string ClienteIdentificacion { get; set; }

        public string Observaciones { get; set; }

        [Required(ErrorMessage = "Debe incluir al menos un detalle")]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un libro en la venta")]
        public List<DetalleVentaRequestDto> Detalles { get; set; }
    }
}
