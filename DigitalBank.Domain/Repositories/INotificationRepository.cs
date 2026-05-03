using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        List<Notification> GetByUserId(int userId);
        void AddNotification(int userId, string title, string message, Domain.Enums.NotificationType type);
    }
}
