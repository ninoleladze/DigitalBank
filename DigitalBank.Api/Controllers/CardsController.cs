using DigitalBank.Application.DTOs.Cards;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Cards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CardsController : ControllerBase
    {
        private readonly ICardService _card;
        private readonly ICurrentUserService _currentUser;

        public CardsController(ICardService card, ICurrentUserService currentUser)
        {
            _card = card;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult IssueCard(IssueCardDto req)
        {
            var result = _card.IssueCard(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMyCards()
        {
            var result = _card.GetMyCards(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetCardById(int id)
        {
            var result = _card.GetCardById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/activate")]
        public IActionResult ActivateCard(int id)
        {
            var result = _card.ActivateCard(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/block")]
        public IActionResult BlockCard(int id)
        {
            var result = _card.BlockCard(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/unblock")]
        public IActionResult UnblockCard(int id)
        {
            var result = _card.UnblockCard(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("daily-limit")]
        public IActionResult SetDailyLimit(SetDailyLimitDto req)
        {
            var result = _card.SetDailyLimit(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }
    }
}
