namespace SmartBook.Domain.Dtos.Response
{
    public class VerLibro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal ValorVentaPublico { get; set; }
        public int Stock { get; set; } // Muestra la cantidad actual en inventario
    }
}