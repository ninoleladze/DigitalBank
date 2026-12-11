using DigitalBank.Application.Interfaces;
using System.Net;
using System.Net.Mail;

namespace DigitalBank.Infrastructure.Auth
{
    // SMTP e-mail sender. Defaults to Gmail; in production any SMTP relay
    // (e.g. Brevo on port 2525, since Render blocks 25/465/587) is configured via Email:* settings.
    public class GmailEmailService : IEmailService
    {
        private readonly string _fromAddress;
        private readonly string _username;
        private readonly string _password;
        private readonly string _host;
        private readonly int _port;

        public GmailEmailService(string fromAddress, string password, string? host = null, int? port = null, string? username = null)
        {
            _fromAddress = fromAddress;
            _password = password;
            _host = string.IsNullOrWhiteSpace(host) ? "smtp.gmail.com" : host;
            _port = port ?? 587;
            _username = string.IsNullOrWhiteSpace(username) ? fromAddress : username;
        }

        public void SendEmail(string subject, string body, string toEmail)
        {
            using var mail = new MailMessage();
            mail.From = new MailAddress(_fromAddress, "DigitalBank");
            mail.Subject = subject;
            mail.To.Add(toEmail);
            mail.Body = body;
            mail.IsBodyHtml = true;

            using var smtpClient = new SmtpClient(_host)
            {
                Port = _port,
                EnableSsl = true,
                Credentials = new NetworkCredential(_username, _password),
            };

            smtpClient.Send(mail);
        }
    }
}
