
using System;
using System.Collections.Generic;

namespace SmartBook.Domain.Entities
{
    public class Venta 
    {
        public int Id { get; set; }
        public string NumeroReciboPago { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<DetalleVenta> Detalles { get; set; }
    }
}
  