using DigitalBank.Application.DTOs.UserDevices;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.UserDevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserDevicesController : ControllerBase
    {
        private readonly IUserDeviceService _device;
        private readonly ICurrentUserService _currentUser;

        public UserDevicesController(IUserDeviceService device, ICurrentUserService currentUser)
        {
            _device = device;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult Register([FromBody] RegisterDeviceDto req)
        {
            var result = _device.RegisterDevice(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMy()
        {
            var result = _device.GetMyDevices(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/trust")]
        public IActionResult Trust(int id)
        {
            var result = _device.TrustDevice(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var result = _device.RemoveDevice(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
