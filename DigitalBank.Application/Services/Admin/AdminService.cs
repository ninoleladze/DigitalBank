using DigitalBank.Application.DTOs.Admin;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepo;
        private readonly ILoanRepository _loanRepo;
        private readonly ISupportRepository _supportRepo;
        private readonly IAccountRepository _accountRepo;
        private readonly INotificationRepository _notificationRepo;

        public AdminService(
            IUserRepository userRepo,
            ILoanRepository loanRepo,
            ISupportRepository supportRepo,
            IAccountRepository accountRepo,
            INotificationRepository notificationRepo)
        {
            _userRepo = userRepo;
            _loanRepo = loanRepo;
            _supportRepo = supportRepo;
            _accountRepo = accountRepo;
            _notificationRepo = notificationRepo;
        }

        public Result<GetAdminStatsDto> GetStats()
        {
            var usersWithProfiles = _userRepo.GetAllWithProfiles();
            var accounts          = _accountRepo.GetAll().Where(a => !a.IsDeleted).ToList();
            var loans             = _loanRepo.GetAll().Where(l => !l.IsDeleted).ToList();
            var tickets           = _supportRepo.GetAll().Where(t => !t.IsDeleted).ToList();

            return Result<GetAdminStatsDto>.Ok(new GetAdminStatsDto
            {
                TotalUsers           = usersWithProfiles.Count(u => u.Role == UserRole.Customer),
                PendingKyc           = usersWithProfiles.Count(u => u.Role == UserRole.Customer && (u.Profile == null || !u.Profile.IsKycVerified)),
                TotalAccounts        = accounts.Count,
                TotalBalance         = accounts.Sum(a => a.Balance),
                ActiveLoans          = loans.Count(l => l.LoanStatus == LoanStatus.Active),
                PendingLoans         = loans.Count(l => l.LoanStatus == LoanStatus.Pending),
                TotalLoanOutstanding = loans.Where(l => l.LoanStatus == LoanStatus.Active).Sum(l => l.RemainingAmount),
                OpenTickets          = tickets.Count(t => t.TicketStatus == TicketStatus.Open || t.TicketStatus == TicketStatus.InProgress)
            });
        }

        public Result<List<GetAdminUserDto>> GetAllUsers()
        {
            var users = _userRepo.GetAllWithProfiles();

            var result = users.Select(u => new GetAdminUserDto
            {
                Id           = u.Id,
                FirstName    = u.FirstName,
                LastName     = u.LastName,
                Email        = u.Email,
                PhoneNumber  = u.PhoneNumber,
                Role         = u.Role.ToString(),
                IsVerified   = u.IsVerified,
                IsKycVerified = u.Profile?.IsKycVerified ?? false,
                AccountCount = u.Accounts.Count(a => !a.IsDeleted),
                CreatedAt    = u.CreatedAt
            }).ToList();

            return Result<List<GetAdminUserDto>>.Ok(result);
        }

        public Result<string> ApproveKyc(int userId)
        {
            var user = _userRepo.GetByIdWithProfile(userId);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (user.Profile == null)
            {
                user.Profile = new UserProfile { UserId = userId };
                _userRepo.SaveChanges();
            }

            if (user.Profile.IsKycVerified)
                return Result<string>.BadRequest("KYC is already verified.");

            user.Profile.IsKycVerified = true;
            user.Profile.KycVerifiedAt = DateTime.UtcNow;
            user.Profile.UpdatedAt     = DateTime.UtcNow;

            _userRepo.SaveChanges();

            _notificationRepo.AddNotification(userId, "KYC Verified", "Your identity has been successfully verified. All features are now unlocked.", NotificationType.System);

            return Result<string>.Ok("KYC approved.");
        }

        public Result<string> RejectKyc(int userId)
        {
            var user = _userRepo.GetByIdWithProfile(userId);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (user.Profile == null)
            {
                user.Profile = new UserProfile { UserId = userId };
                _userRepo.SaveChanges();
            }

            user.Profile.IsKycVerified = false;
            user.Profile.KycVerifiedAt = null;
            user.Profile.UpdatedAt     = DateTime.UtcNow;

            _userRepo.SaveChanges();

            _notificationRepo.AddNotification(userId, "KYC Rejected", "Your identity verification was not successful. Please resubmit your documents.", NotificationType.System);

            return Result<string>.Ok("KYC rejected.");
        }

        public Result<List<GetAdminLoanDto>> GetAllLoans()
        {
            var loans   = _loanRepo.GetAll().Where(l => !l.IsDeleted).OrderByDescending(l => l.CreatedAt).ToList();
            var userMap = _userRepo.GetAll().ToDictionary(u => u.Id, u => $"{u.FirstName} {u.LastName}");

            var result = loans.Select(l => new GetAdminLoanDto
            {
                Id               = l.Id,
                UserId           = l.UserId,
                UserName         = userMap.TryGetValue(l.UserId, out var name) ? name : "Unknown",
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
            }).ToList();

            return Result<List<GetAdminLoanDto>>.Ok(result);
        }

        public Result<string> ApproveLoan(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);

            if (loan == null || loan.IsDeleted)
                return Result<string>.NotFound("Loan not found.");

            if (loan.LoanStatus != LoanStatus.Pending)
                return Result<string>.BadRequest("Only pending loans can be approved.");

            loan.LoanStatus  = LoanStatus.Active;
            loan.DisbursedAt = DateTime.UtcNow;
            loan.DueDate     = DateTime.UtcNow.AddMonths(loan.TermMonths);
            loan.UpdatedAt   = DateTime.UtcNow;

            _loanRepo.SaveChanges();

            _notificationRepo.AddNotification(
                loan.UserId,
                "Loan Approved",
                $"Your {loan.LoanType} loan of ${loan.Principal:N2} has been approved and disbursed.",
                NotificationType.Loan);

            return Result<string>.Ok("Loan approved.");
        }

        public Result<string> RejectLoan(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);

            if (loan == null || loan.IsDeleted)
                return Result<string>.NotFound("Loan not found.");

            if (loan.LoanStatus != LoanStatus.Pending)
                return Result<string>.BadRequest("Only pending loans can be rejected.");

            loan.IsDeleted = true;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepo.SaveChanges();

            _notificationRepo.AddNotification(
                loan.UserId,
                "Loan Application Declined",
                $"Your {loan.LoanType} loan application for ${loan.Principal:N2} has been declined.",
                NotificationType.Loan);

            return Result<string>.Ok("Loan rejected.");
        }

        public Result<List<GetAdminTicketDto>> GetAllTickets()
        {
            var tickets = _supportRepo.GetAllWithMessages();

            var result = tickets.Select(t => new GetAdminTicketDto
            {
                Id           = t.Id,
                UserId       = t.UserId,
                UserName     = t.User != null ? $"{t.User.FirstName} {t.User.LastName}" : "Unknown",
                TicketNumber = t.TicketNumber,
                Subject      = t.Subject,
                Category     = t.Category,
                TicketStatus = t.TicketStatus.ToString(),
                CreatedAt    = t.CreatedAt,
                ResolvedAt   = t.ResolvedAt,
                Messages     = (t.Messages ?? new()).Select(m => new GetAdminMessageDto
                {
                    Id         = m.Id,
                    Message    = m.Message,
                    IsFromAgent = m.IsFromAgent,
                    SenderName = m.Sender != null ? $"{m.Sender.FirstName} {m.Sender.LastName}" : "Agent",
                    CreatedAt  = m.CreatedAt
                }).OrderBy(m => m.CreatedAt).ToList()
            }).ToList();

            return Result<List<GetAdminTicketDto>>.Ok(result);
        }

        public Result<string> ReplyToTicket(int adminId, AdminReplyDto dto)
        {
            var ticket = _supportRepo.GetByIdWithMessages(dto.TicketId);

            if (ticket == null || ticket.IsDeleted)
                return Result<string>.NotFound("Ticket not found.");

            if (ticket.TicketStatus == TicketStatus.Closed)
                return Result<string>.BadRequest("Cannot reply to a closed ticket.");

            var message = new SupportMessage
            {
                TicketId    = dto.TicketId,
                SenderId    = adminId,
                Message     = dto.Message,
                IsFromAgent = true,
                CreatedAt   = DateTime.UtcNow
            };

            _supportRepo.AddMessage(message);

            if (ticket.TicketStatus == TicketStatus.Open)
            {
                ticket.TicketStatus = TicketStatus.InProgress;
                ticket.UpdatedAt    = DateTime.UtcNow;
            }

            _supportRepo.SaveChanges();

            _notificationRepo.AddNotification(
                ticket.UserId,
                "Support Reply",
                $"Your ticket {ticket.TicketNumber} has a new reply from support.",
                NotificationType.System);

            return Result<string>.Ok("Reply sent.");
        }

        public Result<string> CloseTicket(int adminId, int ticketId)
        {
            var ticket = _supportRepo.GetById(ticketId);

            if (ticket == null || ticket.IsDeleted)
                return Result<string>.NotFound("Ticket not found.");

            if (ticket.TicketStatus == TicketStatus.Closed)
                return Result<string>.BadRequest("Ticket is already closed.");

            ticket.TicketStatus = TicketStatus.Closed;
            ticket.ResolvedAt   = DateTime.UtcNow;
            ticket.UpdatedAt    = DateTime.UtcNow;

            _supportRepo.SaveChanges();

            return Result<string>.Ok("Ticket closed.");
        }
    }
}
