using System;

namespace SmartBook.Domain.Entities
{
    public class Ingreso
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Lote { get; set; }
        public int LibroId { get; set; }
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Propiedad de navegación
        public Libro Libro { get; set; }
    }
}