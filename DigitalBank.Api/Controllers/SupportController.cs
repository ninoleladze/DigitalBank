using DigitalBank.Application.DTOs.Support;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Support;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SupportController : ControllerBase
    {
        private readonly ISupportService _support;
        private readonly ICurrentUserService _currentUser;

        public SupportController(ISupportService support, ICurrentUserService currentUser)
        {
            _support = support;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult CreateTicket(CreateTicketDto req)
        {
            var result = _support.CreateTicket(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMyTickets()
        {
            var result = _support.GetMyTickets(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetTicketById(int id)
        {
            var result = _support.GetTicketById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPost("message")]
        public IActionResult AddMessage(AddMessageDto req)
        {
            var result = _support.AddMessage(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/close")]
        public IActionResult CloseTicket(int id)
        {
            var result = _support.CloseTicket(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
