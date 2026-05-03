using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        List<Transaction> GetByAccountId(int accountId);
        List<Transaction> GetByUserId(int userId);
        Transaction? GetByReferenceNumber(string referenceNumber);
    }
}
