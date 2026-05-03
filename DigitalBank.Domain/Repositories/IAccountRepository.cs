using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IAccountRepository : IRepository<Account>
    {
        List<Account> GetByUserId(int userId);
        Account? GetByAccountNumber(string accountNumber);
        Account? GetByIdWithTransactions(int id);
    }
}
