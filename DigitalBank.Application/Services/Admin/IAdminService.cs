using DigitalBank.Application.DTOs.Admin;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Admin
{
    public interface IAdminService
    {
        Result<GetAdminStatsDto> GetStats();
        Result<List<GetAdminUserDto>> GetAllUsers();
        Result<string> ApproveKyc(int userId);
        Result<string> RejectKyc(int userId);
        Result<List<GetAdminLoanDto>> GetAllLoans();
        Result<string> ApproveLoan(int loanId);
        Result<string> RejectLoan(int loanId);
        Result<List<GetAdminTicketDto>> GetAllTickets();
        Result<string> ReplyToTicket(int adminId, AdminReplyDto dto);
        Result<string> CloseTicket(int adminId, int ticketId);
    }
}
