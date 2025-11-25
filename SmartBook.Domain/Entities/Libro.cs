
using SmartBook.Domain.Enums;
using System;

namespace SmartBook.Domain.Entities
{
    public class Libro 
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nivel { get; set; }
        public int Stock { get; set; }
        public int Tipo { get; set; }  // ← Debe ser int
        public string Editorial { get; set; }
        public int Edicion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
