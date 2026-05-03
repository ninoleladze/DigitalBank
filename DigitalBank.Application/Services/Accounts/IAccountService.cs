using DigitalBank.Application.DTOs.Accounts;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Accounts
{
    public interface IAccountService
    {
        Result<GetAccountDto> CreateAccount(int userId, CreateAccountDto req);
        Result<List<GetAccountDto>> GetMyAccounts(int userId);
        Result<GetAccountDto> GetAccountById(int userId, int accountId);
        Result<string> CloseAccount(int userId, int accountId);
    }
}
