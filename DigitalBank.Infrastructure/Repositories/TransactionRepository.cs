using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext db) : base(db) { }

        public List<Transaction> GetByAccountId(int accountId) =>
            _db.Transactions
                .Where(t => (t.FromAccountId == accountId || t.ToAccountId == accountId) && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();

        public List<Transaction> GetByUserId(int userId) =>
            _db.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => ((t.FromAccountId.HasValue && t.FromAccount!.UserId == userId) ||
                             (t.ToAccountId.HasValue && t.ToAccount!.UserId == userId)) && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .Take(50)
                .ToList();

        public Transaction? GetByReferenceNumber(string referenceNumber) =>
            _db.Transactions.FirstOrDefault(t => t.ReferenceNumber == referenceNumber && !t.IsDeleted);
    }
}
