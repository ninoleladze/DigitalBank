using DigitalBank.Application.DTOs.Loans;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Loans
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IUserRepository _userRepo;
        private readonly INotificationRepository _notificationRepo;

        public LoanService(ILoanRepository loanRepo, IUserRepository userRepo, INotificationRepository notificationRepo)
        {
            _loanRepo = loanRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public Result<GetLoanDto> ApplyForLoan(int userId, ApplyForLoanDto req)
        {
            var user = _userRepo.GetById(userId);

            if (user == null)
                return Result<GetLoanDto>.NotFound("User not found.");

            if (req.PrincipalAmount <= 0)
                return Result<GetLoanDto>.BadRequest("Loan amount must be greater than zero.");

            if (req.TermMonths <= 0)
                return Result<GetLoanDto>.BadRequest("Loan term must be greater than zero.");

            var interestRate = req.LoanType switch
            {
                LoanType.Mortgage => 3.75m,
                LoanType.Auto     => 4.99m,
                LoanType.Business => 6.25m,
                _                 => 7.50m
            };

            var totalAmount    = req.PrincipalAmount + (req.PrincipalAmount * interestRate / 100);
            var monthlyPayment = totalAmount / req.TermMonths;

            var loan = new Loan
            {
                UserId         = userId,
                LoanType       = req.LoanType,
                Principal      = req.PrincipalAmount,
                InterestRate   = interestRate,
                TermMonths     = req.TermMonths,
                MonthlyPayment = monthlyPayment,
                TotalAmount    = totalAmount,
                RemainingAmount = totalAmount
            };

            _loanRepo.Add(loan);
            _loanRepo.SaveChanges();

            _notificationRepo.AddNotification(userId, "Loan Application Received", $"Your {req.LoanType} loan application for ${req.PrincipalAmount:N2} is under review.", NotificationType.Loan);

            return Result<GetLoanDto>.Created(MapToDto(loan));
        }

        public Result<List<GetLoanDto>> GetMyLoans(int userId)
        {
            var loans = _loanRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetLoanDto>>.Ok(loans);
        }

        public Result<GetLoanDto> GetLoanById(int userId, int loanId)
        {
            var loan = _loanRepo.GetById(loanId);

            if (loan == null || loan.IsDeleted)
                return Result<GetLoanDto>.NotFound("Loan not found.");

            if (loan.UserId != userId)
                return Result<GetLoanDto>.Forbidden("This is not your loan.");

            return Result<GetLoanDto>.Ok(MapToDto(loan));
        }

        public Result<string> MakeLoanPayment(int userId, MakeLoanPaymentDto req)
        {
            var loan = _loanRepo.GetById(req.LoanId);

            if (loan == null || loan.IsDeleted)
                return Result<string>.NotFound("Loan not found.");

            if (loan.UserId != userId)
                return Result<string>.Forbidden("This is not your loan.");

            if (loan.LoanStatus != LoanStatus.Active)
                return Result<string>.BadRequest("Loan is not active.");

            if (req.Amount <= 0)
                return Result<string>.BadRequest("Payment amount must be greater than zero.");

            if (req.Amount > loan.RemainingAmount)
                return Result<string>.BadRequest("Payment exceeds remaining loan amount.");

            loan.RemainingAmount -= req.Amount;
            loan.UpdatedAt = DateTime.UtcNow;

            if (loan.RemainingAmount == 0)
                loan.LoanStatus = LoanStatus.PaidOff;

            var payment = new LoanPayment
            {
                LoanId = loan.Id,
                Amount = req.Amount,
                PaidAt = DateTime.UtcNow
            };

            _loanRepo.AddPayment(payment);
            _loanRepo.SaveChanges();

            return Result<string>.Ok("Payment made successfully.");
        }

        public Result<List<GetLoanPaymentDto>> GetLoanPayments(int userId, int loanId)
        {
            var loan = _loanRepo.GetById(loanId);

            if (loan == null || loan.IsDeleted)
                return Result<List<GetLoanPaymentDto>>.NotFound("Loan not found.");

            if (loan.UserId != userId)
                return Result<List<GetLoanPaymentDto>>.Forbidden("This is not your loan.");

            var payments = _loanRepo.GetPaymentsByLoanId(loanId)
                .Select(p => new GetLoanPaymentDto
                {
                    Id     = p.Id,
                    LoanId = p.LoanId,
                    Amount = p.Amount,
                    PaidAt = p.PaidAt
                })
                .ToList();

            return Result<List<GetLoanPaymentDto>>.Ok(payments);
        }

        private static GetLoanDto MapToDto(Loan l) => new()
        {
            Id               = l.Id,
            LoanType         = l.LoanType.ToString(),
            LoanStatus       = l.LoanStatus.ToString(),
            PrincipalAmount  = l.Principal,
            InterestRate     = l.InterestRate,
            TermMonths       = l.TermMonths,
            MonthlyPayment   = l.MonthlyPayment,
            TotalAmount      = l.TotalAmount,
            RemainingBalance = l.RemainingAmount,
            StartDate        = l.DisbursedAt,
            EndDate          = l.DueDate,
            CreatedAt        = l.CreatedAt
        };
    }
}
