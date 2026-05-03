using DigitalBank.Application.DTOs.StandingOrders;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.StandingOrders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StandingOrdersController : ControllerBase
    {
        private readonly IStandingOrderService _standingOrder;
        private readonly ICurrentUserService _currentUser;

        public StandingOrdersController(IStandingOrderService standingOrder, ICurrentUserService currentUser)
        {
            _standingOrder = standingOrder;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateStandingOrderDto req)
        {
            var result = _standingOrder.Create(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMy()
        {
            var result = _standingOrder.GetMyStandingOrders(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _standingOrder.GetById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public IActionResult Cancel(int id)
        {
            var result = _standingOrder.Cancel(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
