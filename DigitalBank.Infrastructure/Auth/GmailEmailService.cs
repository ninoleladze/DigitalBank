using DigitalBank.Application.Interfaces;
using System.Net;
using System.Net.Mail;

namespace DigitalBank.Infrastructure.Auth
{
    public class GmailEmailService : IEmailService
    {
        private readonly string _email;
        private readonly string _password;

        public GmailEmailService(string email, string password)
        {
            _email = email;
            _password = password;
        }

        public void SendEmail(string subject, string body, string toEmail)
        {
            using var mail = new MailMessage();
            mail.From = new MailAddress(_email, "DigitalBank");
            mail.Subject = subject;
            mail.To.Add(toEmail);
            mail.Body = body;
            mail.IsBodyHtml = true;

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(_email, _password),
            };

            smtpClient.Send(mail);
        }
    }
}
