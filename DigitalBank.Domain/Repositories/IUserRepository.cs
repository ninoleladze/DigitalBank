using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User? GetByEmail(string email);
        User? GetByResetCode(string code);
        bool EmailExists(string email);
        List<User> GetAllWithProfiles();
        User? GetByIdWithProfile(int id);
    }
}
