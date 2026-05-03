using DigitalBank.Application.DTOs.Support;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Support
{
    public interface ISupportService
    {
        Result<GetTicketDto> CreateTicket(int userId, CreateTicketDto req);
        Result<List<GetTicketDto>> GetMyTickets(int userId);
        Result<GetTicketDto> GetTicketById(int userId, int ticketId);
        Result<string> AddMessage(int userId, AddMessageDto req);
        Result<string> CloseTicket(int userId, int ticketId);
    }
}
