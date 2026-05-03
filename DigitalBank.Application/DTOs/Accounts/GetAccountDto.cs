namespace DigitalBank.Application.DTOs.Accounts
{
    public class GetAccountDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public string AccountStatus { get; set; }
        public decimal Balance { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime OpenedAt { get; set; }
    }
}
