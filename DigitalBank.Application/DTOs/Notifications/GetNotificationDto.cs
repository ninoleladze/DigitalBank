namespace DigitalBank.Application.DTOs.Notifications
{
    public class GetNotificationDto
    {
        public int Id { get; set; }
        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
