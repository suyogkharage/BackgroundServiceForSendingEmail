using Microsoft.Extensions.Options;
using OrdersBGService.Models;
using System.Net;
using System.Net.Mail;

namespace OrdersBGService.Services
{
    public interface IEmailSender
    {
        Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
    }

    public class SmtpEmailSender : IEmailSender
    {
        private readonly SmtpSettings _opts;
        
        public SmtpEmailSender(IOptions<SmtpSettings> options) => _opts = options.Value;

        public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
        {
            using (var client = new SmtpClient(_opts.Server, _opts.Port))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_opts.FromEmail, _opts.AppPassword);

                var mail = new MailMessage(_opts.FromEmail, to, subject, body);
                mail.IsBodyHtml = true;

                await client.SendMailAsync(mail);
            }
        }
    }
}
