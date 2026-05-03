using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext db) : base(db) { }

        public User? GetByEmail(string email) =>
            _db.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);

        public User? GetByResetCode(string code) =>
            _db.Users.FirstOrDefault(u => u.PasswordResetCode == code && !u.IsDeleted);

        public bool EmailExists(string email) =>
            _db.Users.Any(u => u.Email == email && !u.IsDeleted);

        public List<User> GetAllWithProfiles() =>
            _db.Users
                .Include(u => u.Profile)
                .Include(u => u.Accounts)
                .Where(u => !u.IsDeleted)
                .OrderByDescending(u => u.CreatedAt)
                .ToList();

        public User? GetByIdWithProfile(int id) =>
            _db.Users
                .Include(u => u.Profile)
                .FirstOrDefault(u => u.Id == id && !u.IsDeleted);
    }
}
