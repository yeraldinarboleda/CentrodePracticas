using Application.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class CorreoService : ICorreoService
    {
        private readonly SmtpClient _smtpClient;
        private readonly string _remitente;

        public CorreoService(string host, int port, string remitente, string password)
        {
            _remitente = remitente;
            _smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(remitente, password),
                EnableSsl = true
            };
        }

        public async Task EnviarCorreoAsync(string destinatario, string asunto, string mensaje)
        {
            var mail = new MailMessage(_remitente, destinatario, asunto, mensaje)
            {
                IsBodyHtml = true
            };
            await _smtpClient.SendMailAsync(mail);
        }
    }
}