using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;

namespace DigitalBank.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _db;

        public AuditLogRepository(AppDbContext db) => _db = db;

        public List<AuditLog> GetByUserId(int userId) =>
            _db.AuditLogs.Where(l => l.UserId == userId).OrderByDescending(l => l.CreatedAt).ToList();

        public void Log(int userId, string action, string? ipAddress = null, string? details = null) =>
            _db.AuditLogs.Add(new AuditLog
            {
                UserId = userId,
                Action = action,
                IpAddress = ipAddress,
                Details = details,
                CreatedAt = DateTime.UtcNow
            });

        public void SaveChanges() => _db.SaveChanges();
    }
}
