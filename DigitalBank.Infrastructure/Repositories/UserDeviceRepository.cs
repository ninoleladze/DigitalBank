using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;

namespace DigitalBank.Infrastructure.Repositories
{
    public class UserDeviceRepository : Repository<UserDevice>, IUserDeviceRepository
    {
        public UserDeviceRepository(AppDbContext db) : base(db) { }

        public List<UserDevice> GetByUserId(int userId) =>
            _db.UserDevices.Where(d => d.UserId == userId && !d.IsDeleted).ToList();
    }
}
