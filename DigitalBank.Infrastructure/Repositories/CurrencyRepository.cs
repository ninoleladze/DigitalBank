using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;

namespace DigitalBank.Infrastructure.Repositories
{
    public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
    {
        public CurrencyRepository(AppDbContext db) : base(db) { }

        public Currency? GetByCode(string code) =>
            _db.Currencies.FirstOrDefault(c => c.Code == code && c.IsActive);

        public List<Currency> GetActive() =>
            _db.Currencies.Where(c => c.IsActive).ToList();

        public List<UserCurrency> GetByUserId(int userId) =>
            _db.UserCurrencies.Where(uc => uc.UserId == userId).ToList();

        public bool UserHasCurrency(int userId, int currencyId) =>
            _db.UserCurrencies.Any(uc => uc.UserId == userId && uc.CurrencyId == currencyId);

        public void AddUserCurrency(UserCurrency userCurrency) => _db.UserCurrencies.Add(userCurrency);
    }
}
