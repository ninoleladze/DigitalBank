using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notification;
        private readonly ICurrentUserService _currentUser;

        public NotificationsController(INotificationService notification, ICurrentUserService currentUser)
        {
            _notification = notification;
            _currentUser = currentUser;
        }

        [HttpGet]
        public IActionResult GetMyNotifications()
        {
            var result = _notification.GetMyNotifications(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/read")]
        public IActionResult MarkAsRead(int id)
        {
            var result = _notification.MarkAsRead(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("read-all")]
        public IActionResult MarkAllAsRead()
        {
            var result = _notification.MarkAllAsRead(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(int id)
        {
            var result = _notification.DeleteNotification(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
