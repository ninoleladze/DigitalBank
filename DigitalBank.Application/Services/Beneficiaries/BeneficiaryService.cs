using DigitalBank.Application.DTOs.Beneficiaries;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Beneficiaries
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IBeneficiaryRepository _beneficiaryRepo;
        private readonly IAccountRepository _accountRepo;

        public BeneficiaryService(IBeneficiaryRepository beneficiaryRepo, IAccountRepository accountRepo)
        {
            _beneficiaryRepo = beneficiaryRepo;
            _accountRepo = accountRepo;
        }

        public Result<GetBeneficiaryDto> AddBeneficiary(int userId, AddBeneficiaryDto req)
        {
            if (string.IsNullOrWhiteSpace(req.AccountNumber))
                return Result<GetBeneficiaryDto>.BadRequest("Account number is required.");

            if (string.IsNullOrWhiteSpace(req.Nickname))
                return Result<GetBeneficiaryDto>.BadRequest("Nickname is required.");

            var targetAccount = _accountRepo.GetByAccountNumber(req.AccountNumber);

            if (targetAccount == null || targetAccount.IsDeleted)
                return Result<GetBeneficiaryDto>.NotFound("Account not found.");

            if (targetAccount.UserId == userId)
                return Result<GetBeneficiaryDto>.BadRequest("Cannot add yourself as a beneficiary.");

            if (_beneficiaryRepo.Exists(userId, targetAccount.UserId))
                return Result<GetBeneficiaryDto>.Conflict("Beneficiary already added.");

            var beneficiary = new Beneficiary
            {
                OwnerId = userId,
                BeneficiaryUserId = targetAccount.UserId,
                Nickname = req.Nickname,
                AccountNumber = req.AccountNumber
            };

            _beneficiaryRepo.Add(beneficiary);
            _beneficiaryRepo.SaveChanges();

            return Result<GetBeneficiaryDto>.Created(new GetBeneficiaryDto
            {
                Id = beneficiary.Id,
                Nickname = beneficiary.Nickname,
                AccountNumber = beneficiary.AccountNumber,
                FullName = $"{targetAccount.User?.FirstName} {targetAccount.User?.LastName}"
            });
        }

        public Result<List<GetBeneficiaryDto>> GetMyBeneficiaries(int userId)
        {
            var beneficiaries = _beneficiaryRepo.GetByOwnerId(userId)
                .Select(b => new GetBeneficiaryDto
                {
                    Id = b.Id,
                    Nickname = b.Nickname,
                    AccountNumber = b.AccountNumber,
                    FullName = $"{b.BeneficiaryUser?.FirstName} {b.BeneficiaryUser?.LastName}"
                })
                .ToList();

            return Result<List<GetBeneficiaryDto>>.Ok(beneficiaries);
        }

        public Result<GetBeneficiaryDto> GetBeneficiaryById(int userId, int beneficiaryId)
        {
            var beneficiary = _beneficiaryRepo.GetById(beneficiaryId);

            if (beneficiary == null || beneficiary.IsDeleted)
                return Result<GetBeneficiaryDto>.NotFound("Beneficiary not found.");

            if (beneficiary.OwnerId != userId)
                return Result<GetBeneficiaryDto>.Forbidden("This is not your beneficiary.");

            return Result<GetBeneficiaryDto>.Ok(new GetBeneficiaryDto
            {
                Id = beneficiary.Id,
                Nickname = beneficiary.Nickname,
                AccountNumber = beneficiary.AccountNumber,
                FullName = $"{beneficiary.BeneficiaryUser?.FirstName} {beneficiary.BeneficiaryUser?.LastName}"
            });
        }

        public Result<string> RemoveBeneficiary(int userId, int beneficiaryId)
        {
            var beneficiary = _beneficiaryRepo.GetById(beneficiaryId);

            if (beneficiary == null || beneficiary.IsDeleted)
                return Result<string>.NotFound("Beneficiary not found.");

            if (beneficiary.OwnerId != userId)
                return Result<string>.Forbidden("This is not your beneficiary.");

            beneficiary.IsDeleted = true;
            beneficiary.UpdatedAt = DateTime.UtcNow;

            _beneficiaryRepo.SaveChanges();

            return Result<string>.Ok("Beneficiary removed.");
        }
    }
}
