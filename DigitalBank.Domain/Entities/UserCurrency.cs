using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    
    public class UserCurrency : BaseEntity
    {
        public int UserId { get; set; }
        public int CurrencyId { get; set; }
        public bool IsDefault { get; set; } = false;

        public User User { get; set; }
        public Currency Currency { get; set; }
    }
}
