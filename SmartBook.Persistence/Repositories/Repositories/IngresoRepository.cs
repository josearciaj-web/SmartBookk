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
    public class IngresoRepository : IIngresoRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public IngresoRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Ingreso> CrearAsync(Ingreso ingreso)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO Ingresos (Fecha, Lote, LibroId, Unidades, ValorCompra, ValorVentaPublico, FechaCreacion)
                VALUES (@Fecha, @Lote, @LibroId, @Unidades, @ValorCompra, @ValorVentaPublico, @FechaCreacion);
                SELECT LAST_INSERT_ID();";

            ingreso.Fecha = DateTime.Now;
            ingreso.FechaCreacion = DateTime.Now;

            ingreso.Id = await connection.ExecuteScalarAsync<int>(query, ingreso);

            return ingreso;
        }

        public async Task<Ingreso> ObtenerPorIdAsync(int id)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT i.*, 
                       l.Id, l.Nombre, l.Nivel, l.Stock, l.Tipo, l.Editorial, l.Edicion,
                       l.FechaCreacion, l.FechaActualizacion
                FROM Ingresos i
                INNER JOIN Libros l ON i.LibroId = l.Id
                WHERE i.Id = @Id";

            Ingreso ingreso = null;

            var result = await connection.QueryAsync<Ingreso, Libro, Ingreso>(
                query,
                (ing, lib) =>
                {
                    ingreso = ing;
                    return ing;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return result.FirstOrDefault();
        }

        public async Task<List<Ingreso>> ObtenerTodosAsync(DateTime? desde = null, DateTime? hasta = null, string lote = null, int? libroId = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT i.*, 
                       l.Id, l.Nombre, l.Nivel, l.Stock, l.Tipo, l.Editorial, l.Edicion,
                       l.FechaCreacion, l.FechaActualizacion
                FROM Ingresos i
                INNER JOIN Libros l ON i.LibroId = l.Id
                WHERE 1=1";

            var parameters = new DynamicParameters();

            if (desde.HasValue)
            {
                query += " AND i.Fecha >= @Desde";
                parameters.Add("Desde", desde.Value);
            }

            if (hasta.HasValue)
            {
                query += " AND i.Fecha <= @Hasta";
                parameters.Add("Hasta", hasta.Value.AddDays(1).AddSeconds(-1));
            }

            if (!string.IsNullOrEmpty(lote))
            {
                query += " AND i.Lote = @Lote";
                parameters.Add("Lote", lote);
            }

            if (libroId.HasValue)
            {
                query += " AND i.LibroId = @LibroId";
                parameters.Add("LibroId", libroId.Value);
            }

            query += " ORDER BY i.Fecha DESC";

            var ingresosDict = new Dictionary<int, Ingreso>();

            var result = await connection.QueryAsync<Ingreso, Libro, Ingreso>(
                query,
                (ingreso, libro) =>
                {
                    if (!ingresosDict.TryGetValue(ingreso.Id, out var ingresoEntry))
                    {
                        ingresoEntry = ingreso;
                        ingresosDict.Add(ingresoEntry.Id, ingresoEntry);
                    }
                    return ingresoEntry;
                },
                parameters,
                splitOn: "Id"
            );

            return ingresosDict.Values.ToList();
        }

        public async Task<string> GenerarCodigoLoteAsync()
        {
            using var connection = _dbConnection.CreateConnection();

            var año = DateTime.Now.Year;

            var query = @"
                SELECT COALESCE(MAX(CAST(SUBSTRING_INDEX(Lote, '-', -1) AS UNSIGNED)), 0) 
                FROM Ingresos 
                WHERE Lote LIKE @AñoPattern";

            var maxConsecutivo = await connection.ExecuteScalarAsync<int>(query, new
            {
                AñoPattern = $"{año}-%"
            });

            var nuevoConsecutivo = maxConsecutivo + 1;
            return $"{año}-{nuevoConsecutivo}";
        }

        public async Task<bool> ExisteLoteAsync(string lote)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = "SELECT COUNT(1) FROM Ingresos WHERE Lote = @Lote";

            var count = await connection.ExecuteScalarAsync<int>(query, new { Lote = lote });
            return count > 0;
        }
    }
}