namespace DigitalBank.Application.DTOs.Transactions
{
    public class DepositDto
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
