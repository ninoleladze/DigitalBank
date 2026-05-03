using DigitalBank.Application.DTOs.Notifications;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepo;

        public NotificationService(INotificationRepository notificationRepo) => _notificationRepo = notificationRepo;

        public Result<List<GetNotificationDto>> GetMyNotifications(int userId)
        {
            var notifications = _notificationRepo.GetByUserId(userId)
                .Select(n => new GetNotificationDto
                {
                    Id = n.Id,
                    NotificationType = n.NotificationType.ToString(),
                    Title = n.Title,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    ReadAt = n.ReadAt,
                    CreatedAt = n.CreatedAt
                })
                .ToList();

            return Result<List<GetNotificationDto>>.Ok(notifications);
        }

        public Result<string> MarkAsRead(int userId, int notificationId)
        {
            var notification = _notificationRepo.GetById(notificationId);

            if (notification == null || notification.IsDeleted)
                return Result<string>.NotFound("Notification not found.");

            if (notification.UserId != userId)
                return Result<string>.Forbidden("This is not your notification.");

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;

            _notificationRepo.SaveChanges();

            return Result<string>.Ok("Notification marked as read.");
        }

        public Result<string> MarkAllAsRead(int userId)
        {
            var notifications = _notificationRepo.GetByUserId(userId)
                .Where(n => !n.IsRead)
                .ToList();

            foreach (var n in notifications)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
                n.UpdatedAt = DateTime.UtcNow;
            }

            _notificationRepo.SaveChanges();

            return Result<string>.Ok("All notifications marked as read.");
        }

        public Result<string> DeleteNotification(int userId, int notificationId)
        {
            var notification = _notificationRepo.GetById(notificationId);

            if (notification == null || notification.IsDeleted)
                return Result<string>.NotFound("Notification not found.");

            if (notification.UserId != userId)
                return Result<string>.Forbidden("This is not your notification.");

            notification.IsDeleted = true;
            notification.UpdatedAt = DateTime.UtcNow;

            _notificationRepo.SaveChanges();

            return Result<string>.Ok("Notification deleted.");
        }
    }
}
