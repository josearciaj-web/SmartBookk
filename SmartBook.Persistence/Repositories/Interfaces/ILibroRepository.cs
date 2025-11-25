using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface ILibroRepository
    {
        Task<Libro> CrearAsync(Libro libro);
        Task<Libro> ObtenerPorIdAsync(int id);
        Task<List<Libro>> ObtenerTodosAsync(string nombre = null, string nivel = null, int? tipo = null, string editorial = null, int? edicion = null);
        Task<bool> ActualizarAsync(Libro libro);
        Task<bool> ActualizarStockAsync(int libroId, int cantidad);
        Task<bool> ExisteLibroAsync(string nombre, string nivel, int tipo, int edicion, int? idExcluir = null);
    }
}
