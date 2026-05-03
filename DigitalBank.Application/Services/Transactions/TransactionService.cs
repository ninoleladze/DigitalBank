using DigitalBank.Application.DTOs.Transactions;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Transactions
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepo;
        private readonly IAccountRepository _accountRepo;
        private readonly INotificationRepository _notificationRepo;

        public TransactionService(ITransactionRepository transactionRepo, IAccountRepository accountRepo, INotificationRepository notificationRepo)
        {
            _transactionRepo = transactionRepo;
            _accountRepo = accountRepo;
            _notificationRepo = notificationRepo;
        }

        public Result<GetTransactionDto> Deposit(int userId, DepositDto req)
        {
            if (req.Amount <= 0)
                return Result<GetTransactionDto>.BadRequest("Amount must be greater than zero.");

            var account = _accountRepo.GetById(req.AccountId);

            if (account == null || account.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<GetTransactionDto>.Forbidden("This is not your account.");

            if (account.AccountStatus != AccountStatus.Active)
                return Result<GetTransactionDto>.BadRequest("Account is not active.");

            account.Balance += req.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                ReferenceNumber = GenerateReference(),
                ToAccountId = account.Id,
                Amount = req.Amount,
                CurrencyCode = account.CurrencyCode,
                TransactionType = TransactionType.Deposit,
                TransactionStatus = TransactionStatus.Completed,
                Description = req.Description,
                ProcessedAt = DateTime.UtcNow
            };

            _transactionRepo.Add(transaction);
            _transactionRepo.SaveChanges();

            _notificationRepo.AddNotification(userId, "Deposit Successful", $"${req.Amount} has been deposited to your account.", NotificationType.Transaction);

            return Result<GetTransactionDto>.Ok(MapToDto(transaction));
        }

        public Result<GetTransactionDto> Withdraw(int userId, WithdrawDto req)
        {
            if (req.Amount <= 0)
                return Result<GetTransactionDto>.BadRequest("Amount must be greater than zero.");

            var account = _accountRepo.GetById(req.AccountId);

            if (account == null || account.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<GetTransactionDto>.Forbidden("This is not your account.");

            if (account.AccountStatus != AccountStatus.Active)
                return Result<GetTransactionDto>.BadRequest("Account is not active.");

            if (account.Balance < req.Amount)
                return Result<GetTransactionDto>.BadRequest("Insufficient balance.");

            account.Balance -= req.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                ReferenceNumber = GenerateReference(),
                FromAccountId = account.Id,
                Amount = req.Amount,
                CurrencyCode = account.CurrencyCode,
                TransactionType = TransactionType.Withdrawal,
                TransactionStatus = TransactionStatus.Completed,
                Description = req.Description,
                ProcessedAt = DateTime.UtcNow
            };

            _transactionRepo.Add(transaction);
            _transactionRepo.SaveChanges();

            _notificationRepo.AddNotification(userId, "Withdrawal Successful", $"${req.Amount} has been withdrawn from your account.", NotificationType.Transaction);

            return Result<GetTransactionDto>.Ok(MapToDto(transaction));
        }

        public Result<GetTransactionDto> Transfer(int userId, TransferDto req)
        {
            if (req.Amount <= 0)
                return Result<GetTransactionDto>.BadRequest("Amount must be greater than zero.");

            if (req.FromAccountId == req.ToAccountId)
                return Result<GetTransactionDto>.BadRequest("Cannot transfer to the same account.");

            var fromAccount = _accountRepo.GetById(req.FromAccountId);

            if (fromAccount == null || fromAccount.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Source account not found.");

            if (fromAccount.UserId != userId)
                return Result<GetTransactionDto>.Forbidden("This is not your account.");

            if (fromAccount.AccountStatus != AccountStatus.Active)
                return Result<GetTransactionDto>.BadRequest("Source account is not active.");

            if (fromAccount.Balance < req.Amount)
                return Result<GetTransactionDto>.BadRequest("Insufficient balance.");

            var toAccount = _accountRepo.GetById(req.ToAccountId);

            if (toAccount == null || toAccount.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Destination account not found.");

            if (toAccount.UserId != userId)
                return Result<GetTransactionDto>.Forbidden("Destination account does not belong to you.");

            fromAccount.Balance -= req.Amount;
            fromAccount.UpdatedAt = DateTime.UtcNow;

            toAccount.Balance += req.Amount;
            toAccount.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                ReferenceNumber = GenerateReference(),
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                Amount = req.Amount,
                CurrencyCode = fromAccount.CurrencyCode,
                TransactionType = TransactionType.Transfer,
                TransactionStatus = TransactionStatus.Completed,
                Note = req.Note,
                ProcessedAt = DateTime.UtcNow
            };

            _transactionRepo.Add(transaction);
            _transactionRepo.SaveChanges();

            return Result<GetTransactionDto>.Ok(MapToDto(transaction));
        }

        public Result<GetTransactionDto> SendMoney(int userId, SendMoneyDto req)
        {
            if (req.Amount <= 0)
                return Result<GetTransactionDto>.BadRequest("Amount must be greater than zero.");

            var fromAccount = _accountRepo.GetById(req.FromAccountId);

            if (fromAccount == null || fromAccount.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Source account not found.");

            if (fromAccount.UserId != userId)
                return Result<GetTransactionDto>.Forbidden("This is not your account.");

            if (fromAccount.AccountStatus != AccountStatus.Active)
                return Result<GetTransactionDto>.BadRequest("Source account is not active.");

            if (fromAccount.Balance < req.Amount)
                return Result<GetTransactionDto>.BadRequest("Insufficient balance.");

            var toAccount = _accountRepo.GetByAccountNumber(req.ToAccountNumber);

            if (toAccount == null || toAccount.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Recipient account not found.");

            fromAccount.Balance -= req.Amount;
            fromAccount.UpdatedAt = DateTime.UtcNow;

            toAccount.Balance += req.Amount;
            toAccount.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                ReferenceNumber = GenerateReference(),
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                Amount = req.Amount,
                CurrencyCode = fromAccount.CurrencyCode,
                TransactionType = TransactionType.Payment,
                TransactionStatus = TransactionStatus.Completed,
                Note = req.Note,
                ProcessedAt = DateTime.UtcNow
            };

            _transactionRepo.Add(transaction);
            _transactionRepo.SaveChanges();

            _notificationRepo.AddNotification(toAccount.UserId, "Money Received", $"${req.Amount} has been sent to your account.", NotificationType.Transaction);

            return Result<GetTransactionDto>.Ok(MapToDto(transaction));
        }

        public Result<List<GetTransactionDto>> GetAll(int userId)
        {
            var transactions = _transactionRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetTransactionDto>>.Ok(transactions);
        }

        public Result<List<GetTransactionDto>> GetHistory(int userId, int accountId)
        {
            var account = _accountRepo.GetById(accountId);

            if (account == null || account.IsDeleted)
                return Result<List<GetTransactionDto>>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<List<GetTransactionDto>>.Forbidden("This is not your account.");

            var transactions = _transactionRepo.GetByAccountId(accountId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetTransactionDto>>.Ok(transactions);
        }

        public Result<GetTransactionDto> GetById(int userId, int transactionId)
        {
            var transaction = _transactionRepo.GetById(transactionId);

            if (transaction == null || transaction.IsDeleted)
                return Result<GetTransactionDto>.NotFound("Transaction not found.");

            var ownsFromAccount = transaction.FromAccountId.HasValue &&
                _accountRepo.GetById(transaction.FromAccountId.Value)?.UserId == userId;

            var ownsToAccount = transaction.ToAccountId.HasValue &&
                _accountRepo.GetById(transaction.ToAccountId.Value)?.UserId == userId;

            if (!ownsFromAccount && !ownsToAccount)
                return Result<GetTransactionDto>.Forbidden("Access denied.");

            return Result<GetTransactionDto>.Ok(MapToDto(transaction));
        }

        private static GetTransactionDto MapToDto(Transaction t) => new()
        {
            Id = t.Id,
            ReferenceNumber = t.ReferenceNumber,
            Amount = t.Amount,
            CurrencyCode = t.CurrencyCode,
            TransactionType = t.TransactionType.ToString(),
            TransactionStatus = t.TransactionStatus.ToString(),
            Description = t.Description,
            Note = t.Note,
            ProcessedAt = t.ProcessedAt,
            CreatedAt = t.CreatedAt
        };

        private static string GenerateReference() =>
            $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}
