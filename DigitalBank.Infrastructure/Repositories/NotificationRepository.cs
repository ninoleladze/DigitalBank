using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;

namespace DigitalBank.Infrastructure.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext db) : base(db) { }

        public List<Notification> GetByUserId(int userId) =>
            _db.Notifications
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

        public void AddNotification(int userId, string title, string message, NotificationType type)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                NotificationType = type
            });

            _db.SaveChanges();
        }
    }
}
