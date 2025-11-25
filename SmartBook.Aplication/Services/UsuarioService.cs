using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            EmailService emailService,
            IConfiguration configuration,
            IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _emailService = emailService;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<UsuarioResponseDto> CrearAsync(UsuarioRequestDto request, int usuarioCreadorId, int rolCreador)
        {
            // Solo administradores pueden crear otros administradores
            if (request.Rol == 1 && rolCreador != 1)
            {
                throw new BusinessException("Solo los administradores pueden crear cuentas de administrador");
            }

            // Sanitizar datos
            request.Nombres = SanitizarTexto(RemoverAcentos(request.Nombres));
            request.Email = SanitizarTexto(request.Email.ToLower());
            request.Identificacion = SanitizarTexto(request.Identificacion);

            // Validar que sea correo institucional
            if (!request.Email.EndsWith("@cecar.edu.co"))
            {
                throw new ValidationException("Solo se aceptan correos institucionales de CECAR (@cecar.edu.co)");
            }

            // Validar unicidad
            if (await _usuarioRepository.ExisteIdentificacionAsync(request.Identificacion))
            {
                throw new BusinessException("Ya existe un usuario con esa identificación");
            }

            if (await _usuarioRepository.ExisteEmailAsync(request.Email))
            {
                throw new BusinessException("Ya existe un usuario con ese correo electrónico");
            }

            // Encriptar contraseña
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Crear usuario
            var usuario = _mapper.Map<Usuario>(request);
            usuario.Password = passwordHash;

            var resultado = await _usuarioRepository.CrearAsync(usuario);

            // Generar token de verificación
            var tokenVerificacion = GenerarTokenVerificacion(resultado.Email);

            // Enviar correo de verificación
            await _emailService.EnviarCorreoVerificacionAsync(
                resultado.Email,
                resultado.Nombres,
                tokenVerificacion
            );

            return _mapper.Map<UsuarioResponseDto>(resultado);
        }

        public async Task<List<UsuarioResponseDto>> ObtenerTodosAsync(string nombres = null, int? rol = null)
        {
            var usuarios = await _usuarioRepository.ObtenerTodosAsync(nombres, rol);
            return _mapper.Map<List<UsuarioResponseDto>>(usuarios);
        }

        public async Task<UsuarioResponseDto> ActualizarAsync(ActualizarUsuarioRequestDto request, int usuarioModificadorId, int rolModificador)
        {
            var usuarioExistente = await _usuarioRepository.ObtenerPorIdentificacionAsync(request.Identificacion);

            if (usuarioExistente == null)
            {
                throw new NotFoundException($"No se encontró un usuario con identificación {request.Identificacion}");
            }

            // Solo administradores pueden modificar roles y activar/desactivar cuentas
            if ((request.Rol.HasValue || request.CuentaActiva.HasValue) && rolModificador != 1)
            {
                throw new BusinessException("Solo los administradores pueden modificar roles y estados de cuentas");
            }

            // Solo administradores pueden modificar otros administradores
            if (usuarioExistente.Rol == 1 && rolModificador != 1)
            {
                throw new BusinessException("Solo los administradores pueden modificar cuentas de administrador");
            }

            // Actualizar campos
            if (!string.IsNullOrEmpty(request.Nombres))
            {
                usuarioExistente.Nombres = SanitizarTexto(RemoverAcentos(request.Nombres));
            }

            if (!string.IsNullOrEmpty(request.Email))
            {
                request.Email = SanitizarTexto(request.Email.ToLower());

                if (!request.Email.EndsWith("@cecar.edu.co"))
                {
                    throw new ValidationException("Solo se aceptan correos institucionales de CECAR");
                }

                if (await _usuarioRepository.ExisteEmailAsync(request.Email, usuarioExistente.Id))
                {
                    throw new BusinessException("Ya existe otro usuario con ese correo electrónico");
                }

                usuarioExistente.Email = request.Email;
            }

            if (request.Rol.HasValue)
            {
                usuarioExistente.Rol = request.Rol.Value;
            }

            if (request.CuentaActiva.HasValue)
            {
                usuarioExistente.CuentaActiva = request.CuentaActiva.Value;
            }

            await _usuarioRepository.ActualizarAsync(usuarioExistente);

            return _mapper.Map<UsuarioResponseDto>(usuarioExistente);
        }

        private string GenerarTokenVerificacion(string email)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim("Tipo", "Verificacion")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToInt32(_configuration["AppSettings:VerificationTokenExpirationMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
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

            texto = Regex.Replace(texto, @"[<>""'/\\;]", "");
            texto = Regex.Replace(texto, @"\s+", " ");

            return texto.Trim();
        }
    }
}