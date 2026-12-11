using DigitalBank.Application.Interfaces;
using DigitalBank.Application.Services.Accounts;
using DigitalBank.Application.Services.Admin;
using DigitalBank.Application.Services.AuditLogs;
using DigitalBank.Application.Services.Auth;
using DigitalBank.Application.Services.Beneficiaries;
using DigitalBank.Application.Services.Cards;
using DigitalBank.Application.Services.Loans;
using DigitalBank.Application.Services.Notifications;
using DigitalBank.Application.Services.StandingOrders;
using DigitalBank.Application.Services.Support;
using DigitalBank.Application.Services.Transactions;
using DigitalBank.Application.Services.UserDevices;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Auth;
using DigitalBank.Infrastructure.Persistence;
using DigitalBank.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DigitalBank.Infrastructure.Extensions
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(o =>
                o.UseNpgsql(ToNpgsqlConnectionString(config.GetConnectionString("Default"))));

            var jwtSettings = new JwtSettings
            {
                Key = config["Jwt:Key"]!,
                Issuer = config["Jwt:Issuer"]!,
                Audience = config["Jwt:Audience"]!
            };

            services.AddSingleton(jwtSettings);
            services.AddSingleton<ITokenProvider, JwtTokenProvider>();

            services.AddSingleton<IEmailService>(new GmailEmailService(
                config["Email:Address"]!,
                config["Email:Password"]!,
                config["Email:Host"],
                int.TryParse(config["Email:Port"], out var port) ? port : null,
                config["Email:Username"]
            ));

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ICardRepository, CardRepository>();
            services.AddScoped<ILoanRepository, LoanRepository>();
            services.AddScoped<IBeneficiaryRepository, BeneficiaryRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<ISupportRepository, SupportRepository>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<IStandingOrderRepository, StandingOrderRepository>();
            services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();

            
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICardService, CardService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<ILoanService, LoanService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ISupportService, SupportService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<IStandingOrderService, StandingOrderService>();
            services.AddScoped<IUserDeviceService, UserDeviceService>();

            return services;
        }

        // Accepts either a normal Npgsql connection string or a URL such as
        // postgresql://user:pass@host/db?sslmode=require (the format Neon and Render give you).
        private static string? ToNpgsqlConnectionString(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                !(value.StartsWith("postgres://") || value.StartsWith("postgresql://")))
                return value;

            var uri = new Uri(value);
            var userInfo = uri.UserInfo.Split(':', 2);
            var builder = new Npgsql.NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
                Database = uri.AbsolutePath.TrimStart('/'),
                Username = Uri.UnescapeDataString(userInfo[0]),
                Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
                SslMode = Npgsql.SslMode.Require
            };
            return builder.ConnectionString;
        }
    }
}
