using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface ICurrencyRepository : IRepository<Currency>
    {
        Currency? GetByCode(string code);
        List<Currency> GetActive();
        List<UserCurrency> GetByUserId(int userId);
        bool UserHasCurrency(int userId, int currencyId);
        void AddUserCurrency(UserCurrency userCurrency);
    }
}
