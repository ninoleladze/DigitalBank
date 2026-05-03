using DigitalBank.Application.DTOs.Notifications;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Notifications
{
    public interface INotificationService
    {
        Result<List<GetNotificationDto>> GetMyNotifications(int userId);
        Result<string> MarkAsRead(int userId, int notificationId);
        Result<string> MarkAllAsRead(int userId);
        Result<string> DeleteNotification(int userId, int notificationId);
    }
}
