using DigitalBank.Application.DTOs.Beneficiaries;
using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Beneficiaries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BeneficiariesController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiary;
        private readonly ICurrentUserService _currentUser;

        public BeneficiariesController(IBeneficiaryService beneficiary, ICurrentUserService currentUser)
        {
            _beneficiary = beneficiary;
            _currentUser = currentUser;
        }

        [HttpPost]
        public IActionResult AddBeneficiary(AddBeneficiaryDto req)
        {
            var result = _beneficiary.AddBeneficiary(_currentUser.GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetMyBeneficiaries()
        {
            var result = _beneficiary.GetMyBeneficiaries(_currentUser.GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetBeneficiaryById(int id)
        {
            var result = _beneficiary.GetBeneficiaryById(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveBeneficiary(int id)
        {
            var result = _beneficiary.RemoveBeneficiary(_currentUser.GetUserId(), id);
            return StatusCode(result.Status, result);
        }
    }
}
