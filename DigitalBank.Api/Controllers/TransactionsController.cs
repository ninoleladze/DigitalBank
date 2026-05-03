using DigitalBank.Application.DTOs.Transactions;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transaction;
        private readonly ICurrentUserService _currentUser;

        public TransactionsController(ITransactionService transaction, ICurrentUserService currentUser)
        {
            _transaction = transaction;
            _currentUser = currentUser;
        }

        [HttpPost("deposit")]
        public IActionResult Deposit(DepositDto req)
        {
            var result = _transaction.Deposit(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw(WithdrawDto req)
        {
            var result = _transaction.Withdraw(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPost("transfer")]
        public IActionResult Transfer(TransferDto req)
        {
            var result = _transaction.Transfer(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPost("send")]
        public IActionResult SendMoney(SendMoneyDto req)
        {
            var result = _transaction.SendMoney(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _transaction.GetAll(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("account/{accountId}")]
        public IActionResult GetHistory(int accountId)
        {
            var result = _transaction.GetHistory(_currentUser.GetUserId(), accountId);
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _transaction.GetById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
