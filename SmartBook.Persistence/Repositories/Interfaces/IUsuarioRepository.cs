using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> CrearAsync(Usuario usuario);
        Task<Usuario> ObtenerPorIdAsync(int id);
        Task<Usuario> ObtenerPorEmailAsync(string email);
        Task<Usuario> ObtenerPorIdentificacionAsync(string identificacion);
        Task<List<Usuario>> ObtenerTodosAsync(string nombres = null, int? rol = null);
        Task<bool> ActualizarAsync(Usuario usuario);
        Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null);
        Task<bool> ExisteEmailAsync(string email, int? idExcluir = null);
        Task<bool> VerificarCuentaAsync(string email);
        Task<bool> ActualizarPasswordAsync(string email, string nuevaPassword);
    }
}
