using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.AuditLogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLog;
        private readonly ICurrentUserService _currentUser;

        public AuditLogsController(IAuditLogService auditLog, ICurrentUserService currentUser)
        {
            _auditLog = auditLog;
            _currentUser = currentUser;
        }

        [HttpGet]
        public IActionResult GetMyLogs()
        {
            var result = _auditLog.GetMyLogs(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }
    }
}
