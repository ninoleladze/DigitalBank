using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string AccountNumber { get; set; }
        public string Iban { get; set; }
        public int UserId { get; set; }
        public AccountType AccountType { get; set; }
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
        public decimal Balance { get; set; } = 0;
        public string CurrencyCode { get; set; } = "USD";
        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }

        
        public User User { get; set; }

        
        public List<Card> Cards { get; set; } = new();
        public List<Transaction> OutgoingTransactions { get; set; } = new();
        public List<Transaction> IncomingTransactions { get; set; } = new();
        public List<StandingOrder> StandingOrders { get; set; } = new();
    }
}
