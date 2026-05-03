using DigitalBank.Application.DTOs.Accounts;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IUserRepository _userRepo;

        public AccountService(IAccountRepository accountRepo, IUserRepository userRepo)
        {
            _accountRepo = accountRepo;
            _userRepo = userRepo;
        }

        public Result<GetAccountDto> CreateAccount(int userId, CreateAccountDto req)
        {
            var user = _userRepo.GetById(userId);

            if (user == null)
                return Result<GetAccountDto>.NotFound("User not found.");

            var account = new Account
            {
                UserId = userId,
                AccountType = req.AccountType,
                CurrencyCode = req.CurrencyCode,
                AccountNumber = GenerateAccountNumber(),
                Iban = GenerateIban()
            };

            _accountRepo.Add(account);
            _accountRepo.SaveChanges();

            return Result<GetAccountDto>.Created(MapToDto(account));
        }

        public Result<List<GetAccountDto>> GetMyAccounts(int userId)
        {
            var accounts = _accountRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetAccountDto>>.Ok(accounts);
        }

        public Result<GetAccountDto> GetAccountById(int userId, int accountId)
        {
            var account = _accountRepo.GetById(accountId);

            if (account == null || account.IsDeleted)
                return Result<GetAccountDto>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<GetAccountDto>.Forbidden("This is not your account.");

            return Result<GetAccountDto>.Ok(MapToDto(account));
        }

        public Result<string> CloseAccount(int userId, int accountId)
        {
            var account = _accountRepo.GetById(accountId);

            if (account == null || account.IsDeleted)
                return Result<string>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<string>.Forbidden("This is not your account.");

            if (account.Balance > 0)
                return Result<string>.BadRequest("Cannot close account with remaining balance.");

            account.AccountStatus = AccountStatus.Closed;
            account.ClosedAt = DateTime.UtcNow;
            account.IsDeleted = true;
            account.UpdatedAt = DateTime.UtcNow;

            _accountRepo.SaveChanges();

            return Result<string>.Ok("Account closed successfully.");
        }

        private static GetAccountDto MapToDto(Account a) => new()
        {
            Id = a.Id,
            AccountNumber = a.AccountNumber,
            Iban = a.Iban,
            AccountType = a.AccountType.ToString(),
            AccountStatus = a.AccountStatus.ToString(),
            Balance = a.Balance,
            CurrencyCode = a.CurrencyCode,
            OpenedAt = a.OpenedAt
        };

        private static string GenerateAccountNumber() =>
            string.Concat(Enumerable.Range(0, 12).Select(_ => new Random().Next(0, 9).ToString()));

        private static string GenerateIban() =>
            $"GB{new Random().Next(10, 99)}DBNK{string.Concat(Enumerable.Range(0, 16).Select(_ => new Random().Next(0, 9).ToString()))}";
    }
}
