namespace DigitalBank.Application.DTOs.Transactions
{
    public class SendMoneyDto
    {
        public int FromAccountId { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
    }
}
