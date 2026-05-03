using DigitalBank.Application.DTOs.Auth;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly ICurrentUserService _currentUser;

        public AuthController(IAuthService auth, ICurrentUserService currentUser)
        {
            _auth = auth;
            _currentUser = currentUser;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto req)
        {
            var result = _auth.Register(req);
            return StatusCode(result.Status, result);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto req)
        {
            var result = _auth.Login(req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("verify-email")]
        public IActionResult VerifyEmail(VerifyEmailDto req)
        {
            var result = _auth.VerifyEmail(req);
            return StatusCode(result.Status, result);
        }

        [HttpPost("forgot-password/{email}")]
        public IActionResult ForgotPassword(string email)
        {
            var result = _auth.ForgotPassword(email);
            return StatusCode(result.Status, result);
        }

        [HttpPut("reset-password")]
        public IActionResult ResetPassword(ResetPasswordDto req)
        {
            var result = _auth.ResetPassword(req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("change-password")]
        [Authorize]
        public IActionResult ChangePassword(ChangePasswordDto req)
        {
            var result = _auth.ChangePassword(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }
    }
}
