using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class StandingOrderRepository : Repository<StandingOrder>, IStandingOrderRepository
    {
        public StandingOrderRepository(AppDbContext db) : base(db) { }

        public List<StandingOrder> GetByAccountId(int accountId) =>
            _db.StandingOrders.Where(o => o.AccountId == accountId && !o.IsDeleted).ToList();

        public List<StandingOrder> GetByUserId(int userId) =>
            _db.StandingOrders.Include(o => o.Account)
                .Where(o => o.Account.UserId == userId && !o.IsDeleted).ToList();

        public override StandingOrder? GetById(int id) =>
            _db.StandingOrders.Include(o => o.Account).FirstOrDefault(o => o.Id == id);
    }
}
