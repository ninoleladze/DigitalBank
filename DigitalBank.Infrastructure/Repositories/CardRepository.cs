using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class CardRepository : Repository<Card>, ICardRepository
    {
        public CardRepository(AppDbContext db) : base(db) { }

        public List<Card> GetByAccountId(int accountId) =>
            _db.Cards.Where(c => c.AccountId == accountId && !c.IsDeleted).ToList();

        public override Card? GetById(int id) =>
            _db.Cards.Include(c => c.Account).FirstOrDefault(c => c.Id == id);

        public List<Card> GetByUserId(int userId) =>
            _db.Cards
                .Include(c => c.Account)
                .Where(c => c.Account.UserId == userId && !c.IsDeleted)
                .ToList();
    }
}
