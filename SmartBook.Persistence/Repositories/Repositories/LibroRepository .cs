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
    public class LibroRepository : ILibroRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public LibroRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Libro> CrearAsync(Libro libro)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO Libros (Nombre, Nivel, Stock, Tipo, Editorial, Edicion, FechaCreacion)
                VALUES (@Nombre, @Nivel, @Stock, @Tipo, @Editorial, @Edicion, @FechaCreacion);
                SELECT LAST_INSERT_ID();";

            libro.FechaCreacion = DateTime.Now;
            libro.Stock = 0;

            libro.Id = await connection.ExecuteScalarAsync<int>(query, libro);

            return libro;
        }

        public async Task<Libro> ObtenerPorIdAsync(int id)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Libros WHERE Id = @Id";

            return await connection.QueryFirstOrDefaultAsync<Libro>(query, new { Id = id });
        }

        public async Task<List<Libro>> ObtenerTodosAsync(string nombre = null, string nivel = null, int? tipo = null, string editorial = null, int? edicion = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT * FROM Libros WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(nombre))
            {
                query += " AND Nombre LIKE @Nombre";
                parameters.Add("Nombre", $"%{nombre}%");
            }

            if (!string.IsNullOrEmpty(nivel))
            {
                query += " AND Nivel LIKE @Nivel";
                parameters.Add("Nivel", $"%{nivel}%");
            }

            if (tipo.HasValue)
            {
                query += " AND Tipo = @Tipo";
                parameters.Add("Tipo", tipo.Value);
            }

            if (!string.IsNullOrEmpty(editorial))
            {
                query += " AND Editorial LIKE @Editorial";
                parameters.Add("Editorial", $"%{editorial}%");
            }

            if (edicion.HasValue)
            {
                query += " AND Edicion = @Edicion";
                parameters.Add("Edicion", edicion.Value);
            }

            query += " ORDER BY FechaCreacion DESC";

            var result = await connection.QueryAsync<Libro>(query, parameters);
            return result.ToList();
        }

        public async Task<bool> ActualizarAsync(Libro libro)
        {
            using var connection = _dbConnection.CreateConnection();

            libro.FechaActualizacion = DateTime.Now;

            var query = @"
                UPDATE Libros 
                SET Nombre = @Nombre,
                    Nivel = @Nivel,
                    Tipo = @Tipo,
                    Editorial = @Editorial,
                    Edicion = @Edicion,
                    FechaActualizacion = @FechaActualizacion
                WHERE Id = @Id";

            var rowsAffected = await connection.ExecuteAsync(query, libro);
            return rowsAffected > 0;
        }

        public async Task<bool> ActualizarStockAsync(int libroId, int cantidad)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                UPDATE Libros 
                SET Stock = Stock + @Cantidad,
                    FechaActualizacion = @FechaActualizacion
                WHERE Id = @LibroId";

            var rowsAffected = await connection.ExecuteAsync(query, new
            {
                LibroId = libroId,
                Cantidad = cantidad,
                FechaActualizacion = DateTime.Now
            });

            return rowsAffected > 0;
        }

        public async Task<bool> ExisteLibroAsync(string nombre, string nivel, int tipo, int edicion, int? idExcluir = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT COUNT(1) FROM Libros 
                WHERE Nombre = @Nombre 
                AND Nivel = @Nivel 
                AND Tipo = @Tipo 
                AND Edicion = @Edicion";

            var parameters = new DynamicParameters();
            parameters.Add("Nombre", nombre);
            parameters.Add("Nivel", nivel);
            parameters.Add("Tipo", tipo);
            parameters.Add("Edicion", edicion);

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