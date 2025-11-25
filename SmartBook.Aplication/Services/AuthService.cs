using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Repositories.Interfaces;

namespace SmartBook.Application.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;
        private readonly EmailService _emailService;

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IConfiguration configuration,
            EmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            // Buscar usuario por email
            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(request.Email);

            if (usuario is null)
            {
                throw new UnauthorizedException("Credenciales inválidas");
            }

            // Verificar contraseña
            if (!BCrypt.Net.BCrypt.Verify(request.Password, usuario.Password))
            {
                throw new UnauthorizedException("Credenciales inválidas");
            }

            // Verificar que la cuenta esté verificada
            if (!usuario.CuentaVerificada)
            {
                throw new BusinessException("La cuenta no ha sido verificada. Por favor revise su correo electrónico");
            }

            // Verificar que la cuenta esté activa
            if (!usuario.CuentaActiva)
            {
                throw new BusinessException("La cuenta ha sido desactivada. Contacte al administrador");
            }

            // Generar token JWT
            var token = GenerarToken(usuario);
            var expiracion = DateTime.Now.AddHours(Convert.ToDouble(_configuration["Jwt:ExpirationHours"]));

            return new AuthResponseDto
            {
                Token = token,
                Expiracion = expiracion,
                Usuario = new UsuarioResponseDto
                {
                    Id = usuario.Id,
                    Identificacion = usuario.Identificacion,
                    Nombres = usuario.Nombres,
                    Email = usuario.Email,
                    Rol = usuario.Rol == 1 ? "Administrador" : "Vendedor",        
                    CuentaVerificada = usuario.CuentaVerificada,
                    CuentaActiva = usuario.CuentaActiva
                }
            };
        }

        public async Task<bool> VerificarEmailAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var email = jwtToken.Claims.First(x => x.Type == ClaimTypes.Email).Value;

                // Verificar la cuenta
                var resultado = await _usuarioRepository.VerificarCuentaAsync(email);

                if (resultado)
                {
                    // Enviar correo de confirmación
                    var usuario = await _usuarioRepository.ObtenerPorEmailAsync(email);
                    await _emailService.EnviarCorreoConfirmacionCuentaAsync(usuario.Email, usuario.Nombres);
                }

                return resultado;
            }
            catch (Exception)
            {
                throw new BusinessException("Token de verificación inválido o expirado");
            }
        }

        public async Task<bool> SolicitarRestablecimientoPasswordAsync(string email)
        {
            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(email);

            if (usuario is null)
            {
                throw new NotFoundException("No se encontró un usuario con ese correo electrónico");
            }

            // Generar token de restablecimiento
            var token = GenerarTokenRestablecimiento(usuario.Email);


            // Enviar correo con el token
            await _emailService.EnviarCorreoRestablecimientoPasswordAsync(email, usuario.Nombres, token);

            return true;
        }

        public async Task<bool> RestablecerPasswordAsync(ResetPasswordRequestDto request)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]);

                tokenHandler.ValidateToken(request.Token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var email = jwtToken.Claims.First(x => x.Type == ClaimTypes.Email).Value;

                // Encriptar nueva contraseña
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.NuevaPassword);

                // Actualizar contraseña
                var resultado = await _usuarioRepository.ActualizarPasswordAsync(email, passwordHash);

                if (resultado)
                {
                    // Notificar por correo
                    var usuario = await _usuarioRepository.ObtenerPorEmailAsync(email);
                    await _emailService.EnviarCorreoPasswordRestablecidaAsync(email, usuario.Nombres);
                }

                return resultado;
            }
            catch (Exception)
            {
                throw new BusinessException("Token de restablecimiento inválido o expirado");
            }
        }

        private string GenerarToken(Domain.Entities.Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nombres),
                new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
                new Claim("Identificacion", usuario.Identificacion)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(Convert.ToDouble(_configuration["Jwt:ExpirationHours"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerarTokenRestablecimiento(string email)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim("Tipo", "Restablecimiento")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }



}

