using DigitalBank.Application.DTOs.Admin;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _admin;
        private readonly ICurrentUserService _currentUser;

        public AdminController(IAdminService admin, ICurrentUserService currentUser)
        {
            _admin = admin;
            _currentUser = currentUser;
        }

        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var result = _admin.GetStats();
            return StatusCode(result.Status, result);
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var result = _admin.GetAllUsers();
            return StatusCode(result.Status, result);
        }

        [HttpPut("users/{id}/kyc-approve")]
        public IActionResult ApproveKyc(int id)
        {
            var result = _admin.ApproveKyc(id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("users/{id}/kyc-reject")]
        public IActionResult RejectKyc(int id)
        {
            var result = _admin.RejectKyc(id);
            return StatusCode(result.Status, result);
        }

        [HttpGet("loans")]
        public IActionResult GetAllLoans()
        {
            var result = _admin.GetAllLoans();
            return StatusCode(result.Status, result);
        }

        [HttpPut("loans/{id}/approve")]
        public IActionResult ApproveLoan(int id)
        {
            var result = _admin.ApproveLoan(id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("loans/{id}/reject")]
        public IActionResult RejectLoan(int id)
        {
            var result = _admin.RejectLoan(id);
            return StatusCode(result.Status, result);
        }

        [HttpGet("support")]
        public IActionResult GetAllTickets()
        {
            var result = _admin.GetAllTickets();
            return StatusCode(result.Status, result);
        }

        [HttpPost("support/reply")]
        public IActionResult ReplyToTicket(AdminReplyDto req)
        {
            var result = _admin.ReplyToTicket(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("support/{id}/close")]
        public IActionResult CloseTicket(int id)
        {
            var result = _admin.CloseTicket(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
