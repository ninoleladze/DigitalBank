using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    public class SupportMessage : BaseEntity
    {
        public int TicketId { get; set; }
        public int SenderId { get; set; }
        public string Message { get; set; }
        public bool IsFromAgent { get; set; } = false;

        
        public SupportTicket Ticket { get; set; }
        public User Sender { get; set; }
    }
}
