using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface ICardRepository : IRepository<Card>
    {
        List<Card> GetByAccountId(int accountId);
        List<Card> GetByUserId(int userId);
    }
}
