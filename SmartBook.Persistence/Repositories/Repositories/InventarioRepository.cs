using Dapper;
using MySql.Data.MySqlClient;
using SmartBook.Domain.Entities;
using SmartBook.Persistence.Context;
using SmartBook.Persistence.Repositories.Interfaces;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public InventarioRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<(Ingreso ingreso, Libro libro, int unidadesVendidas)>> ObtenerInventarioPorLoteAsync(string lote)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT 
                    i.Id, i.Fecha, i.Lote, i.LibroId, i.Unidades, i.ValorCompra, 
                    i.ValorVentaPublico, i.FechaCreacion,
                    l.Id, l.Nombre, l.Nivel, l.Stock, l.Tipo, l.Editorial, l.Edicion,
                    l.FechaCreacion AS LibroFechaCreacion, l.FechaActualizacion,
                    CAST(COALESCE(SUM(dv.Unidades), 0) AS SIGNED) AS UnidadesVendidas
                FROM Ingresos i
                INNER JOIN Libros l ON i.LibroId = l.Id
                LEFT JOIN DetalleVentas dv ON dv.Lote = i.Lote AND dv.LibroId = i.LibroId
                WHERE i.Lote = @Lote
                GROUP BY i.Id, i.Fecha, i.Lote, i.LibroId, i.Unidades, i.ValorCompra, 
                         i.ValorVentaPublico, i.FechaCreacion,
                         l.Id, l.Nombre, l.Nivel, l.Stock, l.Tipo, l.Editorial, l.Edicion,
                         l.FechaCreacion, l.FechaActualizacion";

            var lookupIngreso = new Dictionary<int, (Ingreso ingreso, Libro libro, int unidadesVendidas)>();

            await connection.QueryAsync<Ingreso, Libro, long, Ingreso>(
                query,
                (ingreso, libro, unidadesVendidasLong) =>
                {
                    if (!lookupIngreso.ContainsKey(ingreso.Id))
                    {
                        // Convertir long a int
                        int unidadesVendidas = (int)unidadesVendidasLong;
                        lookupIngreso[ingreso.Id] = (ingreso, libro, unidadesVendidas);
                    }
                    return ingreso;
                },
                new { Lote = lote },
                splitOn: "Id,UnidadesVendidas"
            );

            return lookupIngreso.Values.ToList();
        }

        public async Task<int> ObtenerStockDisponiblePorLoteAsync(string lote, int libroId)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT 
                    i.Unidades - COALESCE(SUM(dv.Unidades), 0) AS StockDisponible
                FROM Ingresos i
                LEFT JOIN DetalleVentas dv ON dv.Lote = i.Lote AND dv.LibroId = i.LibroId
                WHERE i.Lote = @Lote AND i.LibroId = @LibroId
                GROUP BY i.Unidades";

            var stockDisponible = await connection.QueryFirstOrDefaultAsync<int?>(query, new
            {
                Lote = lote,
                LibroId = libroId
            });

            return stockDisponible ?? 0;
        }

        public async Task<List<(string lote, int stockDisponible)>> ObtenerStockPorLibroAsync(int libroId)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT 
                    i.Lote,
                    i.Unidades - COALESCE(SUM(dv.Unidades), 0) AS StockDisponible
                FROM Ingresos i
                LEFT JOIN DetalleVentas dv ON dv.Lote = i.Lote AND dv.LibroId = i.LibroId
                WHERE i.LibroId = @LibroId
                GROUP BY i.Lote, i.Unidades
                HAVING StockDisponible > 0
                ORDER BY i.Fecha ASC";

            var resultado = await connection.QueryAsync<(string lote, int stockDisponible)>(
                query,
                new { LibroId = libroId }
            );

            return resultado.ToList();
        }
    }
}