using DigitalBank.Application.DTOs.AuditLogs;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.AuditLogs
{
    public interface IAuditLogService
    {
        Result<List<GetAuditLogDto>> GetMyLogs(int userId);
    }
}
