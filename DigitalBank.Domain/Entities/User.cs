using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; } = UserRole.Customer;

        public bool IsVerified { get; set; } = false;
        public string? VerificationCode { get; set; }
        public string? PasswordResetCode { get; set; }
        public DateTime? PasswordResetExpiresAt { get; set; }

        
        public UserProfile? Profile { get; set; }

        
        public List<Account> Accounts { get; set; } = new();
        public List<Loan> Loans { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<SupportTicket> SupportTickets { get; set; } = new();

        
        public List<Beneficiary> Beneficiaries { get; set; } = new();

        
        public List<UserCurrency> UserCurrencies { get; set; } = new();

        public List<UserDevice> Devices { get; set; } = new();
        public List<AuditLog> AuditLogs { get; set; } = new();
    }
}
