using Dapper;
using MySql.Data.MySqlClient;
using SmartBook.Domain.Entities;
using SmartBook.Persistence.Context;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public UsuarioRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO Usuarios (Identificacion, Password, Nombres, Email, Rol, CuentaVerificada, CuentaActiva, FechaCreacion)
                VALUES (@Identificacion, @Password, @Nombres, @Email, @Rol, @CuentaVerificada, @CuentaActiva, @FechaCreacion);
                SELECT LAST_INSERT_ID();";

            usuario.FechaCreacion = DateTime.Now;
            usuario.CuentaVerificada = false;
            usuario.CuentaActiva = true;

            usuario.Id = await connection.ExecuteScalarAsync<int>(query, usuario);

            return usuario;
        }

        public async Task<Usuario> ObtenerPorIdAsync(int id)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Usuarios WHERE Id = @Id";

            return await connection.QueryFirstOrDefaultAsync<Usuario>(query, new { Id = id });
        }

        public async Task<Usuario> ObtenerPorEmailAsync(string email)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Usuarios WHERE Email = @Email";

            return await connection.QueryFirstOrDefaultAsync<Usuario>(query, new { Email = email });
        }

        public async Task<Usuario> ObtenerPorIdentificacionAsync(string identificacion)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Usuarios WHERE Identificacion = @Identificacion";

            return await connection.QueryFirstOrDefaultAsync<Usuario>(query, new { Identificacion = identificacion });
        }

        public async Task<List<Usuario>> ObtenerTodosAsync(string nombres = null, int? rol = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Usuarios WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(nombres))
            {
                query += " AND Nombres LIKE @Nombres";
                parameters.Add("Nombres", $"%{nombres}%");
            }

            if (rol.HasValue)
            {
                query += " AND Rol = @Rol";
                parameters.Add("Rol", rol.Value);
            }

            query += " ORDER BY FechaCreacion DESC";

            var result = await connection.QueryAsync<Usuario>(query, parameters);
            return result.ToList();
        }

        public async Task<bool> ActualizarAsync(Usuario usuario)
        {
            using var connection = _dbConnection.CreateConnection();

            usuario.FechaActualizacion = DateTime.Now;

            var query = @"
                UPDATE Usuarios 
                SET Nombres = @Nombres,
                    Email = @Email,
                    Rol = @Rol,
                    CuentaActiva = @CuentaActiva,
                    FechaActualizacion = @FechaActualizacion
                WHERE Identificacion = @Identificacion";

            var rowsAffected = await connection.ExecuteAsync(query, usuario);
            return rowsAffected > 0;
        }

        public async Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT COUNT(1) FROM Usuarios WHERE Identificacion = @Identificacion";
            var parameters = new DynamicParameters();
            parameters.Add("Identificacion", identificacion);

            if (idExcluir.HasValue)
            {
                query += " AND Id != @IdExcluir";
                parameters.Add("IdExcluir", idExcluir.Value);
            }

            var count = await connection.ExecuteScalarAsync<int>(query, parameters);
            return count > 0;
        }

        public async Task<bool> ExisteEmailAsync(string email, int? idExcluir = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT COUNT(1) FROM Usuarios WHERE Email = @Email";
            var parameters = new DynamicParameters();
            parameters.Add("Email", email);

            if (idExcluir.HasValue)
            {
                query += " AND Id != @IdExcluir";
                parameters.Add("IdExcluir", idExcluir.Value);
            }

            var count = await connection.ExecuteScalarAsync<int>(query, parameters);
            return count > 0;
        }

        public async Task<bool> VerificarCuentaAsync(string email)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                UPDATE Usuarios 
                SET CuentaVerificada = TRUE,
                    FechaActualizacion = @FechaActualizacion
                WHERE Email = @Email";

            var rowsAffected = await connection.ExecuteAsync(query, new
            {
                Email = email,
                FechaActualizacion = DateTime.Now
            });

            return rowsAffected > 0;
        }

        public async Task<bool> ActualizarPasswordAsync(string email, string nuevaPassword)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                UPDATE Usuarios 
                SET Password = @Password,
                    FechaActualizacion = @FechaActualizacion
                WHERE Email = @Email";

            var rowsAffected = await connection.ExecuteAsync(query, new
            {
                Email = email,
                Password = nuevaPassword,
                FechaActualizacion = DateTime.Now
            });

            return rowsAffected > 0;
        }
    }
}