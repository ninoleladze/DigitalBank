using DigitalBank.Application.DTOs.StandingOrders;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.StandingOrders
{
    public class StandingOrderService : IStandingOrderService
    {
        private readonly IStandingOrderRepository _standingOrderRepo;
        private readonly IAccountRepository _accountRepo;

        public StandingOrderService(IStandingOrderRepository standingOrderRepo, IAccountRepository accountRepo)
        {
            _standingOrderRepo = standingOrderRepo;
            _accountRepo = accountRepo;
        }

        public Result<GetStandingOrderDto> Create(int userId, CreateStandingOrderDto req)
        {
            if (req.Amount <= 0)
                return Result<GetStandingOrderDto>.BadRequest("Amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(req.ToAccountNumber))
                return Result<GetStandingOrderDto>.BadRequest("Recipient account number is required.");

            if (req.StartDate < DateTime.UtcNow.Date)
                return Result<GetStandingOrderDto>.BadRequest("Start date cannot be in the past.");

            if (req.EndDate.HasValue && req.EndDate <= req.StartDate)
                return Result<GetStandingOrderDto>.BadRequest("End date must be after start date.");

            var account = _accountRepo.GetById(req.AccountId);

            if (account == null || account.IsDeleted)
                return Result<GetStandingOrderDto>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<GetStandingOrderDto>.Forbidden("This is not your account.");

            if (account.AccountStatus != AccountStatus.Active)
                return Result<GetStandingOrderDto>.BadRequest("Account is not active.");

            var order = new StandingOrder
            {
                AccountId = req.AccountId,
                ToAccountNumber = req.ToAccountNumber,
                Amount = req.Amount,
                Description = req.Description,
                Frequency = req.Frequency,
                StartDate = req.StartDate,
                EndDate = req.EndDate,
                NextRunDate = req.StartDate
            };

            _standingOrderRepo.Add(order);
            _standingOrderRepo.SaveChanges();

            return Result<GetStandingOrderDto>.Created(MapToDto(order));
        }

        public Result<List<GetStandingOrderDto>> GetMyStandingOrders(int userId)
        {
            var orders = _standingOrderRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetStandingOrderDto>>.Ok(orders);
        }

        public Result<GetStandingOrderDto> GetById(int userId, int id)
        {
            var order = _standingOrderRepo.GetById(id);

            if (order == null || order.IsDeleted)
                return Result<GetStandingOrderDto>.NotFound("Standing order not found.");

            if (order.Account.UserId != userId)
                return Result<GetStandingOrderDto>.Forbidden("This is not your standing order.");

            return Result<GetStandingOrderDto>.Ok(MapToDto(order));
        }

        public Result<string> Cancel(int userId, int id)
        {
            var order = _standingOrderRepo.GetById(id);

            if (order == null || order.IsDeleted)
                return Result<string>.NotFound("Standing order not found.");

            if (order.Account.UserId != userId)
                return Result<string>.Forbidden("This is not your standing order.");

            if (!order.IsActive)
                return Result<string>.BadRequest("Standing order is already cancelled.");

            order.IsActive = false;
            order.IsDeleted = true;
            order.UpdatedAt = DateTime.UtcNow;

            _standingOrderRepo.SaveChanges();

            return Result<string>.Ok("Standing order cancelled.");
        }

        private static GetStandingOrderDto MapToDto(StandingOrder o) => new()
        {
            Id = o.Id,
            AccountId = o.AccountId,
            ToAccountNumber = o.ToAccountNumber,
            Amount = o.Amount,
            Description = o.Description,
            Frequency = o.Frequency.ToString(),
            StartDate = o.StartDate,
            EndDate = o.EndDate,
            NextRunDate = o.NextRunDate,
            IsActive = o.IsActive
        };
    }
}
