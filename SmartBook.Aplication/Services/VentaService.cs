using AutoMapper;
using Dapper;
using MySql.Data.MySqlClient;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Context;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class VentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly ILibroRepository _libroRepository;
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IIngresoRepository _ingresoRepository;
        private readonly DatabaseConnection _dbConnection;
        private readonly EmailService _emailService;
        private readonly PdfService _pdfService;
        private readonly IMapper _mapper;

        public VentaService(
            IVentaRepository ventaRepository,
            IClienteRepository clienteRepository,
            ILibroRepository libroRepository,
            IInventarioRepository inventarioRepository,
            IIngresoRepository ingresoRepository,
            DatabaseConnection dbConnection,
            EmailService emailService,
            PdfService pdfService,
            IMapper mapper)
        {
            _ventaRepository = ventaRepository;
            _clienteRepository = clienteRepository;
            _libroRepository = libroRepository;
            _inventarioRepository = inventarioRepository;
            _ingresoRepository = ingresoRepository;
            _dbConnection = dbConnection;
            _emailService = emailService;
            _pdfService = pdfService;
            _mapper = mapper;
        }

        public async Task<VentaResponseDto> CrearAsync(VentaRequestDto request, int usuarioId)
        {
            // Validar cliente
            var cliente = await _clienteRepository.ObtenerPorIdentificacionAsync(request.ClienteIdentificacion);
            if (cliente is null)
            {
                throw new NotFoundException($"No se encontró un cliente con identificación {request.ClienteIdentificacion}");
            }

            // Validar unidades positivas
            if (request.Detalles.Any(d => d.Unidades <= 0))
            {
                throw new ValidationException("Las unidades deben ser mayores a 0");
            }

            // Validar disponibilidad de stock por cada detalle
            decimal total = 0;
            var detallesValidados = new List<(DetalleVentaRequestDto detalle, Libro libro, Ingreso ingreso)>();

            foreach (var detalle in request.Detalles)
            {
                // Obtener libro
                var libro = await _libroRepository.ObtenerPorIdAsync(detalle.LibroId);
                if (libro == null)
                {
                    throw new NotFoundException($"No se encontró el libro con ID {detalle.LibroId}");
                }

                // Verificar stock disponible en el lote específico
                var stockDisponible = await _inventarioRepository.ObtenerStockDisponiblePorLoteAsync(detalle.Lote, detalle.LibroId);
                if (stockDisponible < detalle.Unidades)
                {
                    throw new BusinessException($"Stock insuficiente para el libro '{libro.Nombre}' en el lote {detalle.Lote}. Disponible: {stockDisponible}, Solicitado: {detalle.Unidades}");
                }

                // Obtener información del ingreso para el precio
                var ingresos = await _ingresoRepository.ObtenerTodosAsync(lote: detalle.Lote, libroId: detalle.LibroId);
                var ingreso = ingresos.FirstOrDefault();

                if (ingreso == null)
                {
                    throw new NotFoundException($"No se encontró información de precio para el lote {detalle.Lote}");
                }

                total += ingreso.ValorVentaPublico * detalle.Unidades;
                detallesValidados.Add((detalle, libro, ingreso));
            }

            // Iniciar transacción
            using var connection = _dbConnection.CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 1. Crear venta
                var queryVenta = @"
            INSERT INTO Ventas (NumeroReciboPago, Fecha, ClienteId, UsuarioId, Observaciones, Total, FechaCreacion)
            VALUES (@NumeroReciboPago, @Fecha, @ClienteId, @UsuarioId, @Observaciones, @Total, @FechaCreacion);
            SELECT LAST_INSERT_ID();";

                var venta = new Venta
                {
                    NumeroReciboPago = request.NumeroReciboPago,
                    Fecha = DateTime.Now,
                    ClienteId = cliente.Id,
                    UsuarioId = usuarioId,
                    Observaciones = request.Observaciones,
                    Total = total,
                    FechaCreacion = DateTime.Now
                };

                var ventaId = await connection.ExecuteScalarAsync<int>(queryVenta, venta, transaction);

                // 2. Crear detalles y actualizar stock
                var queryDetalle = @"
            INSERT INTO DetalleVentas (VentaId, LibroId, Lote, Unidades, ValorUnitario, Subtotal)
            VALUES (@VentaId, @LibroId, @Lote, @Unidades, @ValorUnitario, @Subtotal)";

                var queryUpdateStock = @"
            UPDATE Libros 
            SET Stock = Stock + @CantidadCambio 
            WHERE Id = @LibroId";

                foreach (var (detalle, libro, ingreso) in detallesValidados)
                {
                    // Insertar detalle
                    var detalleVenta = new DetalleVenta
                    {
                        VentaId = ventaId,
                        LibroId = detalle.LibroId,
                        Lote = detalle.Lote,
                        Unidades = detalle.Unidades,
                        ValorUnitario = ingreso.ValorVentaPublico,
                        Subtotal = ingreso.ValorVentaPublico * detalle.Unidades
                    };

                    await connection.ExecuteAsync(queryDetalle, detalleVenta, transaction);

                    // Actualizar stock (restar unidades)
                    await connection.ExecuteAsync(queryUpdateStock, new
                    {
                        CantidadCambio = -detalle.Unidades,
                        LibroId = detalle.LibroId
                    }, transaction);
                }

                await transaction.CommitAsync();

                // Obtener venta completa con relaciones
                var ventaCompleta = await _ventaRepository.ObtenerPorIdAsync(ventaId);

                // Generar PDF y enviar correo (fuera de la transacción)
                try
                {
                    var pdfBytes = await _pdfService.GenerarComprobanteVentaAsync(ventaCompleta, cliente);
                    await _emailService.EnviarCorreoComprobanteVentaAsync(
                        cliente.Email,
                        cliente.Nombres,
                        pdfBytes,
                        request.NumeroReciboPago
                    );
                }
                catch (Exception ex)
                {
                    // Log el error pero no fallar la venta
                    // La venta ya se guardó exitosamente
                    Console.WriteLine($"Error enviando correo: {ex.Message}");
                }

                return _mapper.Map<VentaResponseDto>(ventaCompleta);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<VentaResponseDto> ObtenerPorIdAsync(int id)
        {
            var venta = await _ventaRepository.ObtenerPorIdAsync(id);

            if (venta == null)
            {
                throw new NotFoundException($"No se encontró la venta con ID {id}");
            }

            return _mapper.Map<VentaResponseDto>(venta);
        }

        public async Task<List<VentaResponseDto>> ObtenerTodosAsync(DateTime? desde = null, DateTime? hasta = null, string clienteIdentificacion = null, int? libroId = null)
        {
            var ventas = await _ventaRepository.ObtenerTodosAsync(desde, hasta, clienteIdentificacion, libroId);
            return _mapper.Map<List<VentaResponseDto>>(ventas);
        }
    }
}
