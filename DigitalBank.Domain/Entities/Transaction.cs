using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public string ReferenceNumber { get; set; }
        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = "USD";
        public TransactionType TransactionType { get; set; }
        public TransactionStatus TransactionStatus { get; set; } = TransactionStatus.Pending;
        public string? Description { get; set; }
        public string? Note { get; set; }
        public DateTime? ProcessedAt { get; set; }

        
        public Account? FromAccount { get; set; }
        public Account? ToAccount { get; set; }
    }
}
