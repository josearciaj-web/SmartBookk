using AutoMapper;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _libroRepository;
        private readonly IMapper _mapper;

        public LibroService(ILibroRepository libroRepository, IMapper mapper)
        {
            _libroRepository = libroRepository;
            _mapper = mapper;
        }

        public async Task<LibroResponseDto> CrearAsync(LibroRequestDto request)
        {
            // Sanitizar datos
            request.Nombre = SanitizarTexto(request.Nombre);
            request.Nivel = SanitizarTexto(request.Nivel);
            request.Editorial = SanitizarTexto(request.Editorial);

            // Validar unicidad
            if (await _libroRepository.ExisteLibroAsync(request.Nombre, request.Nivel, request.Tipo, request.Edicion))
            {
                throw new BusinessException("Ya existe un libro con ese nombre, nivel, tipo y edición");
            }

            // Crear libro
            var libro = _mapper.Map<Libro>(request);
            var resultado = await _libroRepository.CrearAsync(libro);

            return _mapper.Map<LibroResponseDto>(resultado);
        }

        public async Task<LibroResponseDto> ObtenerPorIdAsync(int id)
        {
            var libro = await _libroRepository.ObtenerPorIdAsync(id);

            if (libro is null)
                {
                throw new NotFoundException($"No se encontró el libro con ID {id}");
            }

            return _mapper.Map<LibroResponseDto>(libro);
        }

        public async Task<List<LibroResponseDto>> ObtenerTodosAsync(
            string nombre = null,
            string nivel = null,
            int? tipo = null,
            string editorial = null,
            int? edicion = null)
        {
            var libros = await _libroRepository.ObtenerTodosAsync(nombre, nivel, tipo, editorial, edicion);
            return _mapper.Map<List<LibroResponseDto>>(libros);
        }

        public async Task<LibroResponseDto> ActualizarAsync(int id, LibroRequestDto request)
        {
            var libroExistente = await _libroRepository.ObtenerPorIdAsync(id);

            if (libroExistente is null)
            {
                throw new NotFoundException($"No se encontró el libro con ID {id}");
            }

            // Sanitizar datos
            request.Nombre = SanitizarTexto(request.Nombre);
            request.Nivel = SanitizarTexto(request.Nivel);
            request.Editorial = SanitizarTexto(request.Editorial);

            // Validar unicidad (excluyendo el libro actual)
            if (await _libroRepository.ExisteLibroAsync(request.Nombre, request.Nivel, request.Tipo, request.Edicion, id))
            {
                throw new BusinessException("Ya existe otro libro con ese nombre, nivel, tipo y edición");
            }

            // Actualizar
            libroExistente.Nombre = request.Nombre;
            libroExistente.Nivel = request.Nivel;
            libroExistente.Tipo = request.Tipo;
            libroExistente.Editorial = request.Editorial;
            libroExistente.Edicion = request.Edicion;

            await _libroRepository.ActualizarAsync(libroExistente);

            return _mapper.Map<LibroResponseDto>(libroExistente);
        }

        private string SanitizarTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            texto = Regex.Replace(texto, @"[<>""'/\\;]", "");
            texto = Regex.Replace(texto, @"\s+", " ");

            return texto.Trim();
        }
    }
}