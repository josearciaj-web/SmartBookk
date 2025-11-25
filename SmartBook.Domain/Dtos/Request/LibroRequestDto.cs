using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Dtos.Request
{
    public class LibroRequestDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El nivel es requerido")]
        public string Nivel { get; set; }

        [Required(ErrorMessage = "El tipo es requerido")]
        [Range(1, 2, ErrorMessage = "El tipo debe ser 1 (Student's Book) o 2 (Workbook)")]
        public int Tipo { get; set; }  // ← Debe ser int

        [Required(ErrorMessage = "La editorial es requerida")]
        public string Editorial { get; set; }

        [Required(ErrorMessage = "La edición es requerida")]
        [Range(1, 100, ErrorMessage = "La edición debe ser un número positivo")]
        public int Edicion { get; set; }
    }
}
