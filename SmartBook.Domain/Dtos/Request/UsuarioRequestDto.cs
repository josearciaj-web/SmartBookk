using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class UsuarioRequestDto
    {
        [Required(ErrorMessage = "La identificación es requerida")]
        public string Identificacion { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Los nombres son requeridos")]
        [MinLength(3, ErrorMessage = "Los nombres deben tener al menos 3 caracteres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [RegularExpression(@"^[\w\.-]+@cecar\.edu\.co$", ErrorMessage = "Solo se aceptan correos institucionales de CECAR")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El rol es requerido")]
        [Range(1, 2, ErrorMessage = "El rol debe ser 1 (Administrador) o 2 (Vendedor)")]
        public int Rol { get; set; }
    }
}
