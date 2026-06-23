using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace LinkUpPro.Infrastructure.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress(_settings.NombreRemitente, _settings.CorreoRemitente));
            mensaje.To.Add(MailboxAddress.Parse(destinatario));
            mensaje.Subject = asunto;

            var builder = new BodyBuilder { HtmlBody = cuerpoHtml };
            mensaje.Body = builder.ToMessageBody();

            try
            {
                using var cliente = new SmtpClient();
                await cliente.ConnectAsync(_settings.Servidor, _settings.Puerto, SecureSocketOptions.StartTls);
                await cliente.AuthenticateAsync(_settings.CorreoRemitente, _settings.Contrasena);
                await cliente.SendAsync(mensaje);
                await cliente.DisconnectAsync(quit: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmailService ERROR] No se pudo enviar el correo a {destinatario}. Ex: {ex.Message}");
            }
        }
    }
}
