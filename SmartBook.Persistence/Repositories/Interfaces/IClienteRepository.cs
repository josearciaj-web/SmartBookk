using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente> CrearAsync(Cliente cliente);
        Task<Cliente> ObtenerPorIdentificacionAsync(string identificacion);
        Task<Cliente> ObtenerPorIdAsync(int id);
        Task<List<Cliente>> ObtenerTodosAsync(string nombres = null);
        Task<bool> ActualizarAsync(Cliente cliente);
        Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null);
        Task<bool> ExisteEmailAsync(string email, int? idExcluir = null);
        Task<bool> ExisteCelularAsync(string celular, int? idExcluir = null);
    }
}