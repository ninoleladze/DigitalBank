using DigitalBank.Application.DTOs.Loans;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Loans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loan;
        private readonly ICurrentUserService _currentUser;

        public LoansController(ILoanService loan, ICurrentUserService currentUser)
        {
            _loan = loan;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult ApplyForLoan(ApplyForLoanDto req)
        {
            var result = _loan.ApplyForLoan(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMyLoans()
        {
            var result = _loan.GetMyLoans(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetLoanById(int id)
        {
            var result = _loan.GetLoanById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPost("payment")]
        public IActionResult MakeLoanPayment(MakeLoanPaymentDto req)
        {
            var result = _loan.MakeLoanPayment(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}/payments")]
        public IActionResult GetLoanPayments(int id)
        {
            var result = _loan.GetLoanPayments(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
