namespace DigitalBank.Application.DTOs.Support
{
    public class GetTicketDto
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public string TicketStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public List<GetMessageDto> Messages { get; set; } = new();
    }
}
