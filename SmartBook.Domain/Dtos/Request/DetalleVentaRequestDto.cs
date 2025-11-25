using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class DetalleVentaRequestDto
    {
        [Required(ErrorMessage = "El libro es requerido")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "El lote es requerido")]
        public string Lote { get; set; }

        [Required(ErrorMessage = "Las unidades son requeridas")]
        [Range(1, int.MaxValue, ErrorMessage = "Las unidades deben ser mayores a 0")]
        public int Unidades { get; set; }
    }
}
