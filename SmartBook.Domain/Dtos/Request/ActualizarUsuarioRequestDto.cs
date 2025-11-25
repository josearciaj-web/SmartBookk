using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class ActualizarUsuarioRequestDto
    {
        [Required(ErrorMessage = "La identificación es obligatorio")]
        public string Identificacion { get; set; }

        public string Nombres { get; set; }
        public string Email { get; set; }
        public int? Rol { get; set; }
        public bool? CuentaActiva { get; set; }
    }
}
