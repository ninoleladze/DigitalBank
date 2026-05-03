namespace DigitalBank.Application.DTOs.Admin
{
    public class GetAdminTicketDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string TicketNumber { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public string TicketStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public List<GetAdminMessageDto> Messages { get; set; } = new();
    }

    public class GetAdminMessageDto
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public bool IsFromAgent { get; set; }
        public string SenderName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
