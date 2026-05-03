using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class AccountRepository : Repository<Account>, IAccountRepository
    {
        public AccountRepository(AppDbContext db) : base(db) { }

        public List<Account> GetByUserId(int userId) =>
            _db.Accounts.Where(a => a.UserId == userId && !a.IsDeleted).ToList();

        public Account? GetByAccountNumber(string accountNumber) =>
            _db.Accounts.Include(a => a.User).FirstOrDefault(a => a.AccountNumber == accountNumber && !a.IsDeleted);

        public Account? GetByIdWithTransactions(int id) =>
            _db.Accounts
                .Include(a => a.OutgoingTransactions)
                .Include(a => a.IncomingTransactions)
                .FirstOrDefault(a => a.Id == id && !a.IsDeleted);
    }
}
