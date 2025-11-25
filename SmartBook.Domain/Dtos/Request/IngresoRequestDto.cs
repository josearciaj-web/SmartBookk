using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class IngresoRequestDto
    {
        [Required(ErrorMessage = "El libro es requerido")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "Las unidades son requeridas")]
        [Range(1, int.MaxValue, ErrorMessage = "Las unidades deben ser mayores a 0")]
        public int Unidades { get; set; }

        [Required(ErrorMessage = "El valor de compra es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor de compra debe ser mayor a 0")]
        public decimal ValorCompra { get; set; }

        [Required(ErrorMessage = "El valor de venta es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor de venta debe ser mayor a 0")]
        public decimal ValorVentaPublico { get; set; }
    }
}
