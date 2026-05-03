using DigitalBank.Application.DTOs.Transactions;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Transactions
{
    public interface ITransactionService
    {
        Result<GetTransactionDto> Deposit(int userId, DepositDto req);
        Result<GetTransactionDto> Withdraw(int userId, WithdrawDto req);
        Result<GetTransactionDto> Transfer(int userId, TransferDto req);
        Result<GetTransactionDto> SendMoney(int userId, SendMoneyDto req);
        Result<List<GetTransactionDto>> GetAll(int userId);
        Result<List<GetTransactionDto>> GetHistory(int userId, int accountId);
        Result<GetTransactionDto> GetById(int userId, int transactionId);
    }
}
