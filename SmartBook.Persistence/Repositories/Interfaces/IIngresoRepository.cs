using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface IIngresoRepository
    {
        Task<Ingreso> CrearAsync(Ingreso ingreso);
        Task<Ingreso> ObtenerPorIdAsync(int id);
        Task<List<Ingreso>> ObtenerTodosAsync(DateTime? desde = null, DateTime? hasta = null, string lote = null, int? libroId = null);
        Task<string> GenerarCodigoLoteAsync();
        Task<bool> ExisteLoteAsync(string lote);
    }
}
