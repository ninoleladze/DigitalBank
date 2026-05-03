using DigitalBank.Application.DTOs.Accounts;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _account;
        private readonly ICurrentUserService _currentUser;

        public AccountsController(IAccountService account, ICurrentUserService currentUser)
        {
            _account = account;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult CreateAccount(CreateAccountDto req)
        {
            var result = _account.CreateAccount(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMyAccounts()
        {
            var result = _account.GetMyAccounts(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetAccountById(int id)
        {
            var result = _account.GetAccountById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public IActionResult CloseAccount(int id)
        {
            var result = _account.CloseAccount(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
