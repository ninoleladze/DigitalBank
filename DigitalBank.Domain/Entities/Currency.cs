using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    public class Currency : BaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool IsActive { get; set; } = true;

        
        public List<UserCurrency> UserCurrencies { get; set; } = new();
    }
}
