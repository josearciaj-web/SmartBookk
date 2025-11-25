using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Services;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using System.Threading.Tasks;

namespace SmartBook.WebApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

      
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var resultado = await _authService.LoginAsync(request);
            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(resultado, "Inicio de sesión exitoso"));
        }

        [HttpGet("verificar-email")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerificarEmail([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest(ApiResponse<bool>.ErrorResponse("El token es requerido"));
            }

            var resultado = await _authService.VerificarEmailAsync(token);
            return Ok(ApiResponse<bool>.SuccessResponse(resultado, "Cuenta verificada exitosamente"));
        }

       
        [HttpPost("solicitar-restablecimiento")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SolicitarRestablecimiento([FromBody] string email)
        
        {
            var resultado = await _authService.SolicitarRestablecimientoPasswordAsync(email);
            return Ok(ApiResponse<bool>.SuccessResponse(resultado, "Se ha enviado un correo con las instrucciones"));
        }

        [HttpPost("restablecer-password")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RestablecerPassword([FromBody] ResetPasswordRequestDto request)
        {
            var resultado = await _authService.RestablecerPasswordAsync(request);
            return Ok(ApiResponse<bool>.SuccessResponse(resultado, "Contraseña restablecida exitosamente"));
        }

        [HttpGet("restablecer-password-web")]
        [AllowAnonymous]
        public IActionResult RestablecerPasswordWeb([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Token no proporcionado");
            }

            // Devolver una página HTML simple para que el usuario ingrese la nueva contraseña
            var html = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Restablecer Contraseña - SmartBook</title>
                    <style>
        body {{
            font-family: Arial, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            margin: 0;
        }}
        .container {{
            background: white;
            padding: 40px;
            border-radius: 10px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            max-width: 400px;
            width: 100%;
        }}
        h1 {{
            color: #333;
            margin-bottom: 10px;
            text-align: center;
        }}
        .subtitle {{
            color: #666;
            text-align: center;
            margin-bottom: 30px;
        }}
        input {{
            width: 100%;
            padding: 12px;
            margin: 10px 0;
            border: 2px solid #ddd;
            border-radius: 5px;
            box-sizing: border-box;
            font-size: 16px;
        }}
        button {{
            width: 100%;
            padding: 12px;
            background: #667eea;
            color: white;
            border: none;
            border-radius: 5px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 20px;
        }}
        button:hover {{
            background: #5568d3;
        }}
        .message {{
            margin-top: 20px;
            padding: 10px;
            border-radius: 5px;
            display: none;
        }}
        .success {{
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }}
        .error {{
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }}
                    </style>
                </head>
                <body>
            <div class='container'>
                <h1>🔐 Restablecer Contraseña</h1>
                <p class='subtitle'>SmartBook - CDI CECAR</p>
        
                <input type='hidden' id='token' value='{token}'>
                <input type='email' id='email' placeholder='Tu correo electrónico' required>
                <input type='password' id='password' placeholder='Nueva contraseña (mínimo 8 caracteres)' required>
                <input type='password' id='confirmPassword' placeholder='Confirmar contraseña' required>
        
                    <button onclick='restablecerPassword()'>Restablecer Contraseña</button>
        
                    <div id='message' class='message'></div>
                </div>

                <script>
                    async function restablecerPassword() {{
                        const email = document.getElementById('email').value;
                        const password = document.getElementById('password').value;
                        const confirmPassword = document.getElementById('confirmPassword').value;
                        const token = document.getElementById('token').value;
                        const messageDiv = document.getElementById('message');

                        // Validaciones
                        if (!email || !password || !confirmPassword) {{
                            mostrarMensaje('Por favor completa todos los campos', 'error');
                            return;
            }}

            if (password.length < 8) {{
                mostrarMensaje('La contraseña debe tener al menos 8 caracteres', 'error');
                return;
            }}

            if (password !== confirmPassword) {{
                mostrarMensaje('Las contraseñas no coinciden', 'error');
                return;
            }}

            try {{
                const response = await fetch('http://localhost:7246/api/auth/restablecer-password', {{
                    method: 'POST',
                    headers: {{
                        'Content-Type': 'application/json'
                    }},
                    body: JSON.stringify({{
                        email: email,
                        nuevaPassword: password,
                        token: token
                    }})
                }});

                const data = await response.json();

                if (data.success) {{
                    mostrarMensaje('✓ Contraseña restablecida exitosamente. Ya puedes iniciar sesión.', 'success');
                    setTimeout(() => {{
                        window.location.href = 'http://localhost:7246/swagger';
                    }}, 3000);
                }} else {{
                    mostrarMensaje('Error: ' + data.message, 'error');
                }}
            }} catch (error) {{
                mostrarMensaje('Error al conectar con el servidor', 'error');
            }}
        }}

        function mostrarMensaje(texto, tipo) {{
            const messageDiv = document.getElementById('message');
            messageDiv.textContent = texto;
            messageDiv.className = 'message ' + tipo;
            messageDiv.style.display = 'block';
        }}
                </script>
            </body>
            </html>";

            return Content(html, "text/html");
        }

    }
}