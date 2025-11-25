using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class ClienteRequestDto
    {
        [Required(ErrorMessage = "La identificación es obligatorio")]
        public string Identificacion { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorio")]
        [MinLength(3, ErrorMessage = "Los nombres deben tener al menos 3 caracteres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El celular es obligatorio")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El celular debe tener 10 dígitos")]
        public string Celular { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatorio")]
        public DateTime FechaNacimiento { get; set; }
    }
}
