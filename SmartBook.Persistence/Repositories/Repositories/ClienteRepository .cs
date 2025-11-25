using Dapper;
using SmartBook.Domain.Entities;
using SmartBook.Persistence.Context;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public ClienteRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Cliente> CrearAsync(Cliente cliente)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO Clientes (Identificacion, Nombres, Email, Celular, FechaNacimiento, FechaCreacion)
                VALUES (@Identificacion, @Nombres, @Email, @Celular, @FechaNacimiento, @FechaCreacion);
                SELECT LAST_INSERT_ID();";

            cliente.FechaCreacion = DateTime.Now;
            cliente.Id = await connection.ExecuteScalarAsync<int>(query, cliente);

            return cliente;
        }

        public async Task<Cliente> ObtenerPorIdentificacionAsync(string identificacion)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT * FROM Clientes 
                WHERE Identificacion = @Identificacion";

            return await connection.QueryFirstOrDefaultAsync<Cliente>(query, new { Identificacion = identificacion });
        }

        public async Task<Cliente> ObtenerPorIdAsync(int id)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Clientes WHERE Id = @Id";

            return await connection.QueryFirstOrDefaultAsync<Cliente>(query, new { Id = id });
        }

        public async Task<List<Cliente>> ObtenerTodosAsync(string nombres = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Clientes WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(nombres))
            {
                query += " AND Nombres LIKE @Nombres";
                parameters.Add("Nombres", $"%{nombres}%");
            }

            query += " ORDER BY FechaCreacion DESC";

            var result = await connection.QueryAsync<Cliente>(query, parameters);
            return result.ToList();
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            using var connection = _dbConnection.CreateConnection();

            cliente.FechaActualizacion = DateTime.Now;

            var query = @"
                UPDATE Clientes 
                SET Nombres = @Nombres,
                    Email = @Email,
                    Celular = @Celular,
                    FechaNacimiento = @FechaNacimiento,
                    FechaActualizacion = @FechaActualizacion
                WHERE Identificacion = @Identificacion";

            var rowsAffected = await connection.ExecuteAsync(query, cliente);
            return rowsAffected > 0;
        }

        public async Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT COUNT(1) FROM Clientes WHERE Identificacion = @Identificacion";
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

            var query = "SELECT COUNT(1) FROM Clientes WHERE Email = @Email";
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

        public async Task<bool> ExisteCelularAsync(string celular, int? idExcluir = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT COUNT(1) FROM Clientes WHERE Celular = @Celular";
            var parameters = new DynamicParameters();
            parameters.Add("Celular", celular);

            if (idExcluir.HasValue)
            {
                query += " AND Id != @IdExcluir";
                parameters.Add("IdExcluir", idExcluir.Value);
            }

            var count = await connection.ExecuteScalarAsync<int>(query, parameters);
            return count > 0;
        }
    }
}