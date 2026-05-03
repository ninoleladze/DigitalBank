using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class SupportRepository : Repository<SupportTicket>, ISupportRepository
    {
        public SupportRepository(AppDbContext db) : base(db) { }

        public List<SupportTicket> GetByUserId(int userId) =>
            _db.SupportTickets
                .Include(t => t.Messages)
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();

        public SupportTicket? GetByIdWithMessages(int id) =>
            _db.SupportTickets
                .Include(t => t.Messages)
                .FirstOrDefault(t => t.Id == id && !t.IsDeleted);

        public void AddMessage(SupportMessage message) => _db.SupportMessages.Add(message);

        public string GenerateTicketNumber() =>
            $"TKT{DateTime.UtcNow:yyyyMMdd}{new Random().Next(1000, 9999)}";

        public List<SupportTicket> GetAllWithMessages() =>
            _db.SupportTickets
                .Include(t => t.User)
                .Include(t => t.Messages).ThenInclude(m => m.Sender)
                .Where(t => !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
    }
}
