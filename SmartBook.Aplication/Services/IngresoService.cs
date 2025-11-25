using AutoMapper;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class IngresoService
    {
        private readonly IIngresoRepository _ingresoRepository;
        private readonly ILibroRepository _libroRepository;
        private readonly IMapper _mapper;

        public IngresoService(
            IIngresoRepository ingresoRepository, 
            ILibroRepository libroRepository,
            IMapper mapper)
        {
            _ingresoRepository = ingresoRepository;
            _libroRepository = libroRepository;
            _mapper = mapper;
        }

        public async Task<IngresoResponseDto> CrearAsync(IngresoRequestDto request)
        {
            // Validar que el libro existe
            var libro = await _libroRepository.ObtenerPorIdAsync(request.LibroId);
            if (libro == null)
            {
                throw new NotFoundException($"No se encontró el libro con ID {request.LibroId}");
            }

            // Generar código de lote automático
            var lote = await _ingresoRepository.GenerarCodigoLoteAsync();

            // Crear ingreso
            var ingreso = _mapper.Map<Ingreso>(request);
            ingreso.Lote = lote;

            var resultado = await _ingresoRepository.CrearAsync(ingreso);

            // Actualizar stock del libro
            await _libroRepository.ActualizarStockAsync(request.LibroId, request.Unidades);

            return _mapper.Map<IngresoResponseDto>(resultado);
        }

        public async Task<IngresoResponseDto> ObtenerPorIdAsync(int id)
        {
            var ingreso = await _ingresoRepository.ObtenerPorIdAsync(id);

            if (ingreso == null)
            {
                throw new NotFoundException($"No se encontró el ingreso con ID {id}");
            }

            return _mapper.Map<IngresoResponseDto>(ingreso);
        }

        public async Task<List<IngresoResponseDto>> ObtenerTodosAsync(
            DateTime? desde = null,
            DateTime? hasta = null,
            string lote = null,
            int? libroId = null)
        {
            var ingresos = await _ingresoRepository.ObtenerTodosAsync(desde, hasta, lote, libroId);
            return _mapper.Map<List<IngresoResponseDto>>(ingresos);
        }
    }
}