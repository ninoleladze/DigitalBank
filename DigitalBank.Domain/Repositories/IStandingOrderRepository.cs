using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IStandingOrderRepository : IRepository<StandingOrder>
    {
        List<StandingOrder> GetByAccountId(int accountId);
        List<StandingOrder> GetByUserId(int userId);
    }
}
