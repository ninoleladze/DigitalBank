using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class Card : BaseEntity
    {
        public int AccountId { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public CardType CardType { get; set; }
        public CardStatus CardStatus { get; set; } = CardStatus.Inactive;
        public DateTime ExpiryDate { get; set; }
        public string Cvv { get; set; }
        public decimal DailyLimit { get; set; } = 1000;
        public decimal? CreditLimit { get; set; }
        public bool IsVirtual { get; set; } = false;

        
        public Account Account { get; set; }
    }
}
