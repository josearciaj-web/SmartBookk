using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarCorreoVerificacionAsync(string destinatario, string nombre, string token)
        {
            var linkVerificacion = $"https://localhost:7246/api/auth/verificar-email?token={token}";

            var asunto = "Verificación de Cuenta - SmartBook CDI";
            var cuerpo = GenerarPlantillaVerificacion(nombre, linkVerificacion);

            await EnviarCorreoAsync(destinatario, asunto, cuerpo);
        }

        public async Task EnviarCorreoConfirmacionCuentaAsync(string destinatario, string nombre)
        {
            var asunto = "Cuenta Verificada Exitosamente - SmartBook CDI";
            var cuerpo = GenerarPlantillaConfirmacion(nombre);

            await EnviarCorreoAsync(destinatario, asunto, cuerpo);
        }

        public async Task EnviarCorreoRestablecimientoPasswordAsync(string destinatario, string nombre, string token)
        {
            var linkRestablecimiento = $"https://localhost:7246/api/auth/restablecer-password-web?token={token}";

            var asunto = "Restablecimiento de Contraseña - SmartBook CDI";
            var cuerpo = GenerarPlantillaRestablecimiento(nombre, linkRestablecimiento);

            await EnviarCorreoAsync(destinatario, asunto, cuerpo);
        }

        public async Task EnviarCorreoPasswordRestablecidaAsync(string destinatario, string nombre)
        {
            var asunto = "Contraseña Actualizada - SmartBook CDI";
            var cuerpo = GenerarPlantillaPasswordActualizada(nombre);

            await EnviarCorreoAsync(destinatario, asunto, cuerpo);
        }

        public async Task EnviarCorreoComprobanteVentaAsync(string destinatario, string nombre, byte[] pdfBytes, string numeroRecibo)
        {
            var asunto = $"Comprobante de Compra #{numeroRecibo} - SmartBook CDI";
            var cuerpo = GenerarPlantillaComprobante(nombre, numeroRecibo);

            await EnviarCorreoConAdjuntoAsync(destinatario, asunto, cuerpo, pdfBytes, $"Comprobante_{numeroRecibo}.pdf");
        }

        private async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(
                _configuration["Email:SenderName"],
                _configuration["Email:SenderEmail"]
            ));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));
            mensaje.Subject = asunto;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = cuerpoHtml
            };

            mensaje.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _configuration["Email:SmtpServer"],
                int.Parse(_configuration["Email:SmtpPort"]),
                SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(
                _configuration["Email:Username"],
                _configuration["Email:Password"]
            );

            await smtp.SendAsync(mensaje);
            await smtp.DisconnectAsync(true);
        }

        private async Task EnviarCorreoConAdjuntoAsync(string destinatario, string asunto, string cuerpoHtml, byte[] archivoBytes, string nombreArchivo)
        {
            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(
                _configuration["Email:SenderName"],
                _configuration["Email:SenderEmail"]
            ));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));
            mensaje.Subject = asunto;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = cuerpoHtml
            };

            bodyBuilder.Attachments.Add(nombreArchivo, archivoBytes, ContentType.Parse("application/pdf"));

            mensaje.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _configuration["Email:SmtpServer"],
                int.Parse(_configuration["Email:SmtpPort"]),
                SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(
                _configuration["Email:Username"],
                _configuration["Email:Password"]
            );

            await smtp.SendAsync(mensaje);
            await smtp.DisconnectAsync(true);
        }

        private string GenerarPlantillaVerificacion(string nombre, string link)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; margin-bottom: 30px; }}
        h1 {{ color: #003366; }}
        .content {{ line-height: 1.6; color: #333; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #003366; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Verificación de Cuenta</h1>
        </div>
        <div class='content'>
            <p>Hola {nombre},</p>
            <p>Gracias por registrarte en SmartBook - Centro de Idiomas CECAR.</p>
            <p>Para completar tu registro, por favor verifica tu cuenta haciendo clic en el siguiente botón:</p>
            <div style='text-align: center;'>
                <a href='{link}' class='button'>Verificar Cuenta</a>
            </div>
            <p>Este enlace es válido por 1 hora.</p>
            <p>Si no solicitaste esta cuenta, puedes ignorar este correo.</p>
        </div>
        <div class='footer'>
            <p>SmartBook - Centro de Idiomas CECAR<br>
            Sincelejo, Sucre - Colombia</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerarPlantillaConfirmacion(string nombre)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        h1 {{ color: #28a745; text-align: center; }}
        .content {{ line-height: 1.6; color: #333; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1>✓ Cuenta Verificada</h1>
        <div class='content'>
            <p>Hola {nombre},</p>
            <p>Tu cuenta ha sido verificada exitosamente.</p>
            <p>Ya puedes iniciar sesión y comenzar a usar SmartBook.</p>
            <p>¡Bienvenido al Centro de Idiomas CECAR!</p>
        </div>
        <div class='footer'>
            <p>SmartBook - Centro de Idiomas CECAR</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerarPlantillaRestablecimiento(string nombre, string link)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        h1 {{ color: #dc3545; }}
        .content {{ line-height: 1.6; color: #333; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #dc3545; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1>Restablecimiento de Contraseña</h1>
        <div class='content'>
            <p>Hola {nombre},</p>
            <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>
            <p>Haz clic en el siguiente botón para crear una nueva contraseña:</p>
            <div style='text-align: center;'>
                <a href='{link}' class='button'>Restablecer Ahora</a>
            </div>
            <p>Este enlace es válido por 1 hora.</p>
            <p>Si no solicitaste este cambio, ignora este correo y tu contraseña permanecerá sin cambios.</p>
        </div>
        <div class='footer'>
            <p>SmartBook - Centro de Idiomas CECAR</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerarPlantillaPasswordActualizada(string nombre)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; }}
        h1 {{ color: #28a745; }}
        .content {{ line-height: 1.6; color: #333; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1>Contraseña Actualizada</h1>
        <div class='content'>
            <p>Hola {nombre},</p>
            <p>Tu contraseña ha sido actualizada exitosamente.</p>
            <p>Ya puedes iniciar sesión con tu nueva contraseña.</p>
        </div>
        <div class='footer'>
            <p>SmartBook - Centro de Idiomas CECAR</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerarPlantillaComprobante(string nombre, string numeroRecibo)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 10px; }}
        h1 {{ color: #003366; }}
        .content {{ line-height: 1.6; color: #333; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1>Comprobante de Compra</h1>
        <div class='content'>
            <p>Hola {nombre},</p>
            <p>Gracias por tu compra en el Centro de Idiomas CECAR.</p>
            <p>Adjunto encontrarás el comprobante de tu compra con número de recibo: <strong>{numeroRecibo}</strong></p>
            <p>Si tienes alguna pregunta, no dudes en contactarnos.</p>
        </div>
        <div class='footer'>
            <p>SmartBook - Centro de Idiomas CECAR<br>
            Sincelejo, Sucre - Colombia</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}