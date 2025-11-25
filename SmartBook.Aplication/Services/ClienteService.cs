using AutoMapper;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IMapper _mapper;

        public ClienteService(IClienteRepository clienteRepository, IMapper mapper)
        {
            _clienteRepository = clienteRepository;
            _mapper = mapper;
        }

        public async Task<ClienteResponseDto> CrearAsync(ClienteRequestDto request)
        {
            // Validar edad mínima (14 años)
            var edad = CalcularEdad(request.FechaNacimiento);
            if (edad < 14)
            {
                throw new ValidationException("El cliente debe tener al menos 14 años");
            }

            // Sanitizar y normalizar datos
            request.Nombres = SanitizarTexto(RemoverAcentos(request.Nombres));
            request.Email = SanitizarTexto(request.Email.ToLower());
            request.Celular = SanitizarTexto(request.Celular);
            request.Identificacion = SanitizarTexto(request.Identificacion);

            // Validar unicidad
            if (await _clienteRepository.ExisteIdentificacionAsync(request.Identificacion))
            {
                throw new BusinessException("Ya existe un cliente con esa identificación");
            }

            if (await _clienteRepository.ExisteEmailAsync(request.Email))
            {
                throw new BusinessException("Ya existe un cliente con ese correo electrónico");
            }

            if (await _clienteRepository.ExisteCelularAsync(request.Celular))
            {
                throw new BusinessException("Ya existe un cliente con ese número de celular");
            }

            // Mapear y crear
            var cliente = _mapper.Map<Cliente>(request);
            var resultado = await _clienteRepository.CrearAsync(cliente);

            return _mapper.Map<ClienteResponseDto>(resultado);
        }

        public async Task<ClienteResponseDto> ObtenerPorIdentificacionAsync(string identificacion)
        {
            var cliente = await _clienteRepository.ObtenerPorIdentificacionAsync(identificacion);

            if (cliente is null)
            {
                throw new NotFoundException($"No se encontró un cliente con identificación {identificacion}");
            }

            return _mapper.Map<ClienteResponseDto>(cliente);
        }

        public async Task<List<ClienteResponseDto>> ObtenerTodosAsync(string nombres = null)
        {
            var clientes = await _clienteRepository.ObtenerTodosAsync(nombres);
            return _mapper.Map<List<ClienteResponseDto>>(clientes);
        }

        public async Task<ClienteResponseDto> ActualizarAsync(string identificacion, ClienteRequestDto request)
        {
            var clienteExistente = await _clienteRepository.ObtenerPorIdentificacionAsync(identificacion);

            if (clienteExistente is null)
            {
                throw new NotFoundException($"No se encontró un cliente con identificación {identificacion}");
            }

            // Validar edad mínima
            var edad = CalcularEdad(request.FechaNacimiento);
            if (edad < 14)
            {
                throw new ValidationException("El cliente debe tener al menos 14 años");
            }

            // Sanitizar datos
            request.Nombres = SanitizarTexto(RemoverAcentos(request.Nombres));
            request.Email = SanitizarTexto(request.Email.ToLower());
            request.Celular = SanitizarTexto(request.Celular);

            // Validar unicidad (excluyendo el cliente actual)
            if (await _clienteRepository.ExisteEmailAsync(request.Email, clienteExistente.Id))
            {
                throw new BusinessException("Ya existe otro cliente con ese correo electrónico");
            }

            if (await _clienteRepository.ExisteCelularAsync(request.Celular, clienteExistente.Id))
            {
                throw new BusinessException("Ya existe otro cliente con ese número de celular");
            }

            // Actualizar datos
            clienteExistente.Nombres = request.Nombres;
            clienteExistente.Email = request.Email;
            clienteExistente.Celular = request.Celular;
            clienteExistente.FechaNacimiento = request.FechaNacimiento;

            await _clienteRepository.ActualizarAsync(clienteExistente);

            return _mapper.Map<ClienteResponseDto>(clienteExistente);
        }

        private int CalcularEdad(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - fechaNacimiento.Year;

            if (fechaNacimiento.Date > hoy.AddYears(-edad))
            {
                edad--;
            }

            return edad;
        }

        private string RemoverAcentos(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            var normalizado = texto.Normalize(NormalizationForm.FormD);
            var sinAcentos = new StringBuilder();

            foreach (var c in normalizado)
            {
                var categoria = CharUnicodeInfo.GetUnicodeCategory(c);
                if (categoria != UnicodeCategory.NonSpacingMark)
                {
                    sinAcentos.Append(c);
                }
            }

            return sinAcentos.ToString().Normalize(NormalizationForm.FormC);
        }

        private string SanitizarTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return texto;

            // Remover caracteres peligrosos para prevenir XSS y SQL Injection
            texto = Regex.Replace(texto, @"[<>""'/\\;]", "");

            // Remover espacios múltiples
            texto = Regex.Replace(texto, @"\s+", " ");

            return texto.Trim();
        }
    }
}