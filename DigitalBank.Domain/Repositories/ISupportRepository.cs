using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface ISupportRepository : IRepository<SupportTicket>
    {
        List<SupportTicket> GetByUserId(int userId);
        SupportTicket? GetByIdWithMessages(int id);
        void AddMessage(SupportMessage message);
        string GenerateTicketNumber();
        List<SupportTicket> GetAllWithMessages();
    }
}
