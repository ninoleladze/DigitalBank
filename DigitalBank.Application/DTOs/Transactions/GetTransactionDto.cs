namespace DigitalBank.Application.DTOs.Transactions
{
    public class GetTransactionDto
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; }
        public string TransactionType { get; set; }
        public string TransactionStatus { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
