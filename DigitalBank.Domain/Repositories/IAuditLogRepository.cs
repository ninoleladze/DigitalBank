using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface IAuditLogRepository
    {
        List<AuditLog> GetByUserId(int userId);
        void Log(int userId, string action, string? ipAddress = null, string? details = null);
        void SaveChanges();
    }
}
