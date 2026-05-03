using DigitalBank.Domain.Enums;

namespace DigitalBank.Application.DTOs.Accounts
{
    public class CreateAccountDto
    {
        public AccountType AccountType { get; set; }
        public string CurrencyCode { get; set; } = "USD";
    }
}
