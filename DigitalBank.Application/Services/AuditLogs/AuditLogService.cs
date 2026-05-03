using DigitalBank.Application.DTOs.AuditLogs;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.AuditLogs
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepo;

        public AuditLogService(IAuditLogRepository auditLogRepo) => _auditLogRepo = auditLogRepo;

        public Result<List<GetAuditLogDto>> GetMyLogs(int userId)
        {
            var logs = _auditLogRepo.GetByUserId(userId)
                .Select(l => new GetAuditLogDto
                {
                    Id = l.Id,
                    Action = l.Action,
                    IpAddress = l.IpAddress,
                    Details = l.Details,
                    CreatedAt = l.CreatedAt
                })
                .ToList();

            return Result<List<GetAuditLogDto>>.Ok(logs);
        }
    }
}
