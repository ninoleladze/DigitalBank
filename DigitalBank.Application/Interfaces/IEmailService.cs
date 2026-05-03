namespace DigitalBank.Application.Interfaces
{
    public interface IEmailService
    {
        void SendEmail(string subject, string body, string toEmail);
    }
}
