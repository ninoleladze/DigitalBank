using DigitalBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanPayment> LoanPayments { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<SupportMessage> SupportMessages { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<UserCurrency> UserCurrencies { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<StandingOrder> StandingOrders { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId);

            
            modelBuilder.Entity<Account>()
                .HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId);

            
            modelBuilder.Entity<Card>()
                .HasOne(c => c.Account)
                .WithMany(a => a.Cards)
                .HasForeignKey(c => c.AccountId);

            
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.FromAccount)
                .WithMany(a => a.OutgoingTransactions)
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.ToAccount)
                .WithMany(a => a.IncomingTransactions)
                .HasForeignKey(t => t.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.User)
                .WithMany(u => u.Loans)
                .HasForeignKey(l => l.UserId);

            
            modelBuilder.Entity<LoanPayment>()
                .HasOne(p => p.Loan)
                .WithMany(l => l.Payments)
                .HasForeignKey(p => p.LoanId);

            
            modelBuilder.Entity<Beneficiary>()
                .HasOne(b => b.Owner)
                .WithMany(u => u.Beneficiaries)
                .HasForeignKey(b => b.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Beneficiary>()
                .HasOne(b => b.BeneficiaryUser)
                .WithMany()
                .HasForeignKey(b => b.BeneficiaryUserId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId);

            
            modelBuilder.Entity<SupportTicket>()
                .HasOne(t => t.User)
                .WithMany(u => u.SupportTickets)
                .HasForeignKey(t => t.UserId);

            
            modelBuilder.Entity<SupportMessage>()
                .HasOne(m => m.Ticket)
                .WithMany(t => t.Messages)
                .HasForeignKey(m => m.TicketId);

            modelBuilder.Entity<SupportMessage>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<UserCurrency>()
                .HasOne(uc => uc.User)
                .WithMany(u => u.UserCurrencies)
                .HasForeignKey(uc => uc.UserId);

            modelBuilder.Entity<UserCurrency>()
                .HasOne(uc => uc.Currency)
                .WithMany(c => c.UserCurrencies)
                .HasForeignKey(uc => uc.CurrencyId);

            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Loan>()
                .Property(l => l.Principal).HasPrecision(18, 2);
            modelBuilder.Entity<Loan>()
                .Property(l => l.InterestRate).HasPrecision(18, 4);
            modelBuilder.Entity<Loan>()
                .Property(l => l.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Loan>()
                .Property(l => l.RemainingAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Loan>()
                .Property(l => l.MonthlyPayment).HasPrecision(18, 2);

            modelBuilder.Entity<LoanPayment>()
                .Property(p => p.Amount).HasPrecision(18, 2);

            modelBuilder.Entity<Card>()
                .Property(c => c.DailyLimit).HasPrecision(18, 2);
            modelBuilder.Entity<Card>()
                .Property(c => c.CreditLimit).HasPrecision(18, 2);

            modelBuilder.Entity<Currency>()
                .Property(c => c.ExchangeRate).HasPrecision(18, 6);

            
            modelBuilder.Entity<AuditLog>()
                .HasOne(l => l.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<StandingOrder>()
                .HasOne(o => o.Account)
                .WithMany(a => a.StandingOrders)
                .HasForeignKey(o => o.AccountId);

            modelBuilder.Entity<StandingOrder>()
                .Property(o => o.Amount).HasPrecision(18, 2);

            
            modelBuilder.Entity<UserDevice>()
                .HasOne(d => d.User)
                .WithMany(u => u.Devices)
                .HasForeignKey(d => d.UserId);
        }
    }
}
