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
    public class VentaRepository : IVentaRepository
    {
        private readonly DatabaseConnection _dbConnection;

        public VentaRepository(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<int> CrearAsync(Venta venta)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO Ventas (NumeroReciboPago, Fecha, ClienteId, UsuarioId, Observaciones, Total, FechaCreacion)
                VALUES (@NumeroReciboPago, @Fecha, @ClienteId, @UsuarioId, @Observaciones, @Total, @FechaCreacion);
                SELECT LAST_INSERT_ID();";

            venta.Fecha = DateTime.Now;
            venta.FechaCreacion = DateTime.Now;

            var ventaId = await connection.ExecuteScalarAsync<int>(query, venta);

            return ventaId;
        }

        public async Task<bool> CrearDetalleAsync(DetalleVenta detalle)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                INSERT INTO DetalleVentas (VentaId, LibroId, Lote, Unidades, ValorUnitario, Subtotal)
                VALUES (@VentaId, @LibroId, @Lote, @Unidades, @ValorUnitario, @Subtotal)";

            var rowsAffected = await connection.ExecuteAsync(query, detalle);
            return rowsAffected > 0;
        }

        public async Task<Venta> ObtenerPorIdAsync(int id)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT v.*,
                       c.Id, c.Identificacion, c.Nombres, c.Email, c.Celular, c.FechaNacimiento, 
                       c.FechaCreacion, c.FechaActualizacion,
                       u.Id, u.Identificacion, u.Password, u.Nombres, u.Email, u.Rol, 
                       u.CuentaVerificada, u.CuentaActiva, u.FechaCreacion, u.FechaActualizacion
                FROM Ventas v
                INNER JOIN Clientes c ON v.ClienteId = c.Id
                INNER JOIN Usuarios u ON v.UsuarioId = u.Id
                WHERE v.Id = @Id";

            Venta venta = null;

            await connection.QueryAsync<Venta, Cliente, Usuario, Venta>(
                query,
                (v, c, u) =>
                {
                    venta = v;
                    return v;
                },
                new { Id = id },
                splitOn: "Id,Id"
            );

            if (venta != null)
            {
                venta.Detalles = await ObtenerDetallesPorVentaIdAsync(id);
            }

            return venta;
        }

        public async Task<List<DetalleVenta>> ObtenerDetallesPorVentaIdAsync(int ventaId)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT dv.*,
                       l.Id, l.Nombre, l.Nivel, l.Stock, l.Tipo, l.Editorial, l.Edicion,
                       l.FechaCreacion, l.FechaActualizacion
                FROM DetalleVentas dv
                INNER JOIN Libros l ON dv.LibroId = l.Id
                WHERE dv.VentaId = @VentaId";

            var detallesDict = new Dictionary<int, DetalleVenta>();

            await connection.QueryAsync<DetalleVenta, Libro, DetalleVenta>(
                query,
                (detalle, libro) =>
                {
                    if (!detallesDict.TryGetValue(detalle.Id, out var detalleEntry))
                    {
                        detalleEntry = detalle;
                        detallesDict.Add(detalleEntry.Id, detalleEntry);
                    }
                    return detalleEntry;
                },
                new { VentaId = ventaId },
                splitOn: "Id"
            );

            return detallesDict.Values.ToList();
        }

        public async Task<List<Venta>> ObtenerTodosAsync(DateTime? desde = null, DateTime? hasta = null, string clienteIdentificacion = null, int? libroId = null)
        {
            using var connection = _dbConnection.CreateConnection();

            var query = @"
                SELECT DISTINCT v.*,
                       c.Id, c.Identificacion, c.Nombres, c.Email, c.Celular, c.FechaNacimiento, 
                       c.FechaCreacion, c.FechaActualizacion,
                       u.Id, u.Identificacion, u.Password, u.Nombres, u.Email, u.Rol, 
                       u.CuentaVerificada, u.CuentaActiva, u.FechaCreacion, u.FechaActualizacion
                FROM Ventas v
                INNER JOIN Clientes c ON v.ClienteId = c.Id
                INNER JOIN Usuarios u ON v.UsuarioId = u.Id";

            var parameters = new DynamicParameters();

            if (libroId.HasValue)
            {
                query += " INNER JOIN DetalleVentas dv ON v.Id = dv.VentaId";
            }

            query += " WHERE 1=1";

            if (desde.HasValue)
            {
                query += " AND v.Fecha >= @Desde";
                parameters.Add("Desde", desde.Value);
            }

            if (hasta.HasValue)
            {
                query += " AND v.Fecha <= @Hasta";
                parameters.Add("Hasta", hasta.Value.AddDays(1).AddSeconds(-1));
            }

            if (!string.IsNullOrEmpty(clienteIdentificacion))
            {
                query += " AND c.Identificacion = @ClienteIdentificacion";
                parameters.Add("ClienteIdentificacion", clienteIdentificacion);
            }

            if (libroId.HasValue)
            {
                query += " AND dv.LibroId = @LibroId";
                parameters.Add("LibroId", libroId.Value);
            }

            query += " ORDER BY v.Fecha DESC";

            var ventasDict = new Dictionary<int, Venta>();

            await connection.QueryAsync<Venta, Cliente, Usuario, Venta>(
                query,
                (venta, cliente, usuario) =>
                {
                    if (!ventasDict.TryGetValue(venta.Id, out var ventaEntry))
                    {
                        ventaEntry = venta;
                        ventasDict.Add(ventaEntry.Id, ventaEntry);
                    }
                    return ventaEntry;
                },
                parameters,
                splitOn: "Id,Id"
            );

            // Cargar detalles para cada venta
            foreach (var venta in ventasDict.Values)
            {
                venta.Detalles = await ObtenerDetallesPorVentaIdAsync(venta.Id);
            }

            return ventasDict.Values.ToList();
        }
    }
}