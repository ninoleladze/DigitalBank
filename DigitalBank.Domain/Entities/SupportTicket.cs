using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class SupportTicket : BaseEntity
    {
        public int UserId { get; set; }
        public string TicketNumber { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public TicketStatus TicketStatus { get; set; } = TicketStatus.Open;
        public DateTime? ResolvedAt { get; set; }

        
        public User User { get; set; }

        
        public List<SupportMessage> Messages { get; set; } = new();
    }
}
