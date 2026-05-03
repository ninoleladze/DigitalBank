using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IUserDeviceRepository : IRepository<UserDevice>
    {
        List<UserDevice> GetByUserId(int userId);
    }
}
