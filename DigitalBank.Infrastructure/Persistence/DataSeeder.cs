using BCrypt.Net;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Persistence
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any()) return;

            
            var currencies = new List<Currency>
            {
                new() { Code = "USD", Name = "US Dollar",       Symbol = "$",  ExchangeRate = 1.000000m, IsActive = true },
                new() { Code = "EUR", Name = "Euro",             Symbol = "€",  ExchangeRate = 0.921000m, IsActive = true },
                new() { Code = "GBP", Name = "British Pound",   Symbol = "£",  ExchangeRate = 0.793000m, IsActive = true },
                new() { Code = "GEL", Name = "Georgian Lari",   Symbol = "₾",  ExchangeRate = 2.720000m, IsActive = true },
                new() { Code = "JPY", Name = "Japanese Yen",     Symbol = "¥",  ExchangeRate = 149.500000m, IsActive = true },
                new() { Code = "CAD", Name = "Canadian Dollar",  Symbol = "CA$", ExchangeRate = 1.360000m, IsActive = true },
                new() { Code = "CHF", Name = "Swiss Franc",      Symbol = "Fr", ExchangeRate = 0.905000m, IsActive = true },
            };
            db.Currencies.AddRange(currencies);
            db.SaveChanges();

            var usd = currencies[0]; var eur = currencies[1];
            var gbp = currencies[2]; var gel = currencies[3];
            var jpy = currencies[4]; var cad = currencies[5];
            var chf = currencies[6];

            
            static string AccountNumber() =>
                string.Concat(Enumerable.Range(0, 10).Select(_ => Random.Shared.Next(0, 10).ToString()));

            static string Iban(string accNum) =>
                $"GB{Random.Shared.Next(10, 99)}DBNK{accNum.PadLeft(14, '0')}";

            static string CardNum() =>
                string.Concat(Enumerable.Range(0, 4)
                    .Select(_ => Random.Shared.Next(1000, 9999).ToString())
                    .Select((s, i) => i < 3 ? s + " " : s));

            static string Cvv() => Random.Shared.Next(100, 999).ToString();

            static string Ref() => $"TXN{Guid.NewGuid().ToString("N")[..12].ToUpper()}";

            static string TicketNum() => $"TKT-{Random.Shared.Next(10000, 99999)}";

            static DateTime Past(int maxDaysAgo) =>
                DateTime.UtcNow.AddDays(-Random.Shared.Next(1, maxDaysAgo));

            static string Ip() =>
                $"{Random.Shared.Next(10, 220)}.{Random.Shared.Next(0, 255)}.{Random.Shared.Next(0, 255)}.{Random.Shared.Next(1, 254)}";

            var hashedPw = BCrypt.Net.BCrypt.HashPassword("Password123!");

            
            var admin = new User
            {
                FirstName = "Alex", LastName = "Johnson",
                Email = "admin@digitalbank.com", Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                PhoneNumber = "+1-555-0100", Role = UserRole.Admin,
                IsVerified = true, CreatedAt = DateTime.UtcNow.AddMonths(-18)
            };
            var sarah = new User
            {
                FirstName = "Sarah", LastName = "Mitchell",
                Email = "sarah.mitchell@email.com", Password = hashedPw,
                PhoneNumber = "+1-555-0101", Role = UserRole.Customer,
                IsVerified = true, CreatedAt = DateTime.UtcNow.AddMonths(-14)
            };
            var michael = new User
            {
                FirstName = "Michael", LastName = "Chen",
                Email = "michael.chen@email.com", Password = hashedPw,
                PhoneNumber = "+1-555-0102", Role = UserRole.Customer,
                IsVerified = true, CreatedAt = DateTime.UtcNow.AddMonths(-11)
            };
            var emma = new User
            {
                FirstName = "Emma", LastName = "Williams",
                Email = "emma.williams@email.com", Password = hashedPw,
                PhoneNumber = "+1-555-0103", Role = UserRole.Customer,
                IsVerified = true, CreatedAt = DateTime.UtcNow.AddMonths(-9)
            };
            var james = new User
            {
                FirstName = "James", LastName = "Rodriguez",
                Email = "james.rodriguez@email.com", Password = hashedPw,
                PhoneNumber = "+1-555-0104", Role = UserRole.Customer,
                IsVerified = false, CreatedAt = DateTime.UtcNow.AddMonths(-3)
            };

            db.Users.AddRange(admin, sarah, michael, emma, james);
            db.SaveChanges();

            
            db.UserProfiles.AddRange(
                new UserProfile { UserId = admin.Id,    DateOfBirth = "1985-03-12", NationalId = "GB123456789", Address = "1 Admin Lane",     City = "London",       Country = "UK", ZipCode = "EC1A 1BB", IsKycVerified = true,  KycVerifiedAt = DateTime.UtcNow.AddMonths(-17) },
                new UserProfile { UserId = sarah.Id,    DateOfBirth = "1991-07-24", NationalId = "US987654321", Address = "42 Maple Street",  City = "New York",     Country = "US", ZipCode = "10001",    IsKycVerified = true,  KycVerifiedAt = DateTime.UtcNow.AddMonths(-13) },
                new UserProfile { UserId = michael.Id,  DateOfBirth = "1988-11-05", NationalId = "US456123789", Address = "88 Silicon Way",   City = "San Francisco",Country = "US", ZipCode = "94105",    IsKycVerified = true,  KycVerifiedAt = DateTime.UtcNow.AddMonths(-10) },
                new UserProfile { UserId = emma.Id,     DateOfBirth = "1995-02-18", NationalId = "GB741852963", Address = "15 Oxford Street", City = "Manchester",   Country = "UK", ZipCode = "M1 1AD",   IsKycVerified = true,  KycVerifiedAt = DateTime.UtcNow.AddMonths(-8) },
                new UserProfile { UserId = james.Id,    DateOfBirth = "1999-09-30", NationalId = "US321654987", Address = "7 Sunset Blvd",    City = "Miami",        Country = "US", ZipCode = "33101",    IsKycVerified = false }
            );
            db.SaveChanges();

            
            string sarahChkNum  = AccountNumber(); string sarahSavNum  = AccountNumber(); string sarahInvNum  = AccountNumber();
            string michaelChkNum = AccountNumber(); string michaelSavNum = AccountNumber();
            string emmaChkNum   = AccountNumber(); string emmaSavNum   = AccountNumber();
            string jamesChkNum  = AccountNumber();
            string adminChkNum  = AccountNumber();

            var sarahChecking   = new Account { UserId = sarah.Id,   AccountNumber = sarahChkNum,   Iban = Iban(sarahChkNum),   AccountType = AccountType.Checking,   Balance = 12_450.75m, CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = sarah.CreatedAt };
            var sarahSavings    = new Account { UserId = sarah.Id,   AccountNumber = sarahSavNum,   Iban = Iban(sarahSavNum),   AccountType = AccountType.Savings,    Balance = 38_200.00m, CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = sarah.CreatedAt.AddMonths(1) };
            var sarahInvestment = new Account { UserId = sarah.Id,   AccountNumber = sarahInvNum,   Iban = Iban(sarahInvNum),   AccountType = AccountType.Investment, Balance = 91_750.50m, CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = sarah.CreatedAt.AddMonths(2) };

            var michaelChecking = new Account { UserId = michael.Id, AccountNumber = michaelChkNum, Iban = Iban(michaelChkNum), AccountType = AccountType.Checking,   Balance = 5_830.00m,  CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = michael.CreatedAt };
            var michaelSavings  = new Account { UserId = michael.Id, AccountNumber = michaelSavNum, Iban = Iban(michaelSavNum), AccountType = AccountType.Savings,    Balance = 22_100.00m, CurrencyCode = "EUR", AccountStatus = AccountStatus.Active, OpenedAt = michael.CreatedAt.AddMonths(1) };

            var emmaChecking    = new Account { UserId = emma.Id,    AccountNumber = emmaChkNum,    Iban = Iban(emmaChkNum),    AccountType = AccountType.Checking,   Balance = 3_210.40m,  CurrencyCode = "GBP", AccountStatus = AccountStatus.Active, OpenedAt = emma.CreatedAt };
            var emmaSavings     = new Account { UserId = emma.Id,    AccountNumber = emmaSavNum,    Iban = Iban(emmaSavNum),    AccountType = AccountType.Savings,    Balance = 8_900.00m,  CurrencyCode = "GBP", AccountStatus = AccountStatus.Active, OpenedAt = emma.CreatedAt.AddMonths(1) };

            var jamesChecking   = new Account { UserId = james.Id,   AccountNumber = jamesChkNum,   Iban = Iban(jamesChkNum),   AccountType = AccountType.Checking,   Balance = 740.00m,    CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = james.CreatedAt };

            var adminChecking   = new Account { UserId = admin.Id,   AccountNumber = adminChkNum,   Iban = Iban(adminChkNum),   AccountType = AccountType.Checking,   Balance = 55_000.00m, CurrencyCode = "USD", AccountStatus = AccountStatus.Active, OpenedAt = admin.CreatedAt };

            db.Accounts.AddRange(sarahChecking, sarahSavings, sarahInvestment, michaelChecking, michaelSavings, emmaChecking, emmaSavings, jamesChecking, adminChecking);
            db.SaveChanges();

            
            db.Cards.AddRange(
                
                new Card { AccountId = sarahChecking.Id,   CardNumber = CardNum(), CardHolderName = "SARAH MITCHELL",  CardType = CardType.Debit,  CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(3), Cvv = Cvv(), DailyLimit = 3000m },
                new Card { AccountId = sarahChecking.Id,   CardNumber = CardNum(), CardHolderName = "SARAH MITCHELL",  CardType = CardType.Credit, CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(4), Cvv = Cvv(), DailyLimit = 5000m, CreditLimit = 15000m },
                new Card { AccountId = sarahSavings.Id,    CardNumber = CardNum(), CardHolderName = "SARAH MITCHELL",  CardType = CardType.Debit,  CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(2), Cvv = Cvv(), DailyLimit = 2000m },
                new Card { AccountId = sarahInvestment.Id, CardNumber = CardNum(), CardHolderName = "SARAH MITCHELL",  CardType = CardType.Debit,  CardStatus = CardStatus.Inactive, ExpiryDate = DateTime.UtcNow.AddYears(1), Cvv = Cvv(), DailyLimit = 1000m },
                
                new Card { AccountId = michaelChecking.Id, CardNumber = CardNum(), CardHolderName = "MICHAEL CHEN",    CardType = CardType.Debit,  CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(3), Cvv = Cvv(), DailyLimit = 2500m },
                new Card { AccountId = michaelChecking.Id, CardNumber = CardNum(), CardHolderName = "MICHAEL CHEN",    CardType = CardType.Credit, CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(3), Cvv = Cvv(), DailyLimit = 4000m, CreditLimit = 10000m, IsVirtual = true },
                new Card { AccountId = michaelSavings.Id,  CardNumber = CardNum(), CardHolderName = "MICHAEL CHEN",    CardType = CardType.Debit,  CardStatus = CardStatus.Blocked, ExpiryDate = DateTime.UtcNow.AddYears(2), Cvv = Cvv(), DailyLimit = 1500m },
                
                new Card { AccountId = emmaChecking.Id,    CardNumber = CardNum(), CardHolderName = "EMMA WILLIAMS",   CardType = CardType.Debit,  CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(3), Cvv = Cvv(), DailyLimit = 1500m },
                new Card { AccountId = emmaChecking.Id,    CardNumber = CardNum(), CardHolderName = "EMMA WILLIAMS",   CardType = CardType.Credit, CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(2), Cvv = Cvv(), DailyLimit = 2500m, CreditLimit = 7000m },
                
                new Card { AccountId = jamesChecking.Id,   CardNumber = CardNum(), CardHolderName = "JAMES RODRIGUEZ", CardType = CardType.Debit,  CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(4), Cvv = Cvv(), DailyLimit = 1000m },
                
                new Card { AccountId = adminChecking.Id,   CardNumber = CardNum(), CardHolderName = "ALEX JOHNSON",    CardType = CardType.Credit, CardStatus = CardStatus.Active, ExpiryDate = DateTime.UtcNow.AddYears(5), Cvv = Cvv(), DailyLimit = 10000m, CreditLimit = 50000m }
            );
            db.SaveChanges();

            
            var now = DateTime.UtcNow;
            var txns = new List<Transaction>();

            void AddTx(int? fromId, int? toId, decimal amount, TransactionType type, TransactionStatus status, string desc, int daysAgo)
            {
                var dt = now.AddDays(-daysAgo);
                txns.Add(new Transaction
                {
                    ReferenceNumber = Ref(),
                    FromAccountId = fromId, ToAccountId = toId,
                    Amount = amount, CurrencyCode = "USD",
                    TransactionType = type, TransactionStatus = status,
                    Description = desc, ProcessedAt = status == TransactionStatus.Completed ? dt : null,
                    CreatedAt = dt
                });
            }

            
            AddTx(null,                sarahChecking.Id,  5_000m,  TransactionType.Deposit,    TransactionStatus.Completed, "Salary — October",           90);
            AddTx(null,                sarahChecking.Id,  5_000m,  TransactionType.Deposit,    TransactionStatus.Completed, "Salary — November",          60);
            AddTx(null,                sarahChecking.Id,  5_200m,  TransactionType.Deposit,    TransactionStatus.Completed, "Salary — December",          30);
            AddTx(null,                sarahSavings.Id,   10_000m, TransactionType.Deposit,    TransactionStatus.Completed, "Initial savings deposit",    180);
            AddTx(sarahChecking.Id,    sarahSavings.Id,   1_500m,  TransactionType.Transfer,   TransactionStatus.Completed, "Monthly savings transfer",   75);
            AddTx(sarahChecking.Id,    sarahSavings.Id,   1_500m,  TransactionType.Transfer,   TransactionStatus.Completed, "Monthly savings transfer",   45);
            AddTx(sarahChecking.Id,    sarahSavings.Id,   1_500m,  TransactionType.Transfer,   TransactionStatus.Completed, "Monthly savings transfer",   15);
            AddTx(sarahChecking.Id,    null,              890m,    TransactionType.Payment,    TransactionStatus.Completed, "Netflix & Spotify bundle",   5);
            AddTx(sarahChecking.Id,    null,              230.50m, TransactionType.Payment,    TransactionStatus.Completed, "Whole Foods Market",         3);
            AddTx(sarahChecking.Id,    null,              1_200m,  TransactionType.Payment,    TransactionStatus.Completed, "Rent — January",             2);
            AddTx(sarahChecking.Id,    null,              45.00m,  TransactionType.Withdrawal, TransactionStatus.Completed, "ATM withdrawal",             1);
            AddTx(sarahChecking.Id,    michaelChecking.Id,320m,    TransactionType.Transfer,   TransactionStatus.Completed, "Dinner split",               8);
            AddTx(null,                sarahInvestment.Id,25_000m, TransactionType.Deposit,    TransactionStatus.Completed, "Brokerage transfer in",      120);
            AddTx(sarahChecking.Id,    null,              75.99m,  TransactionType.Payment,    TransactionStatus.Pending,   "Amazon Prime order",         0);
            AddTx(sarahChecking.Id,    null,              199m,    TransactionType.Payment,    TransactionStatus.Failed,    "Flight booking — declined",  6);

            
            AddTx(null,                michaelChecking.Id,4_200m,  TransactionType.Deposit,    TransactionStatus.Completed, "Freelance payment",          50);
            AddTx(null,                michaelChecking.Id,3_800m,  TransactionType.Deposit,    TransactionStatus.Completed, "Freelance payment",          20);
            AddTx(michaelChecking.Id,  null,              750m,    TransactionType.Payment,    TransactionStatus.Completed, "Adobe Creative Cloud",       10);
            AddTx(michaelChecking.Id,  null,              1_100m,  TransactionType.Payment,    TransactionStatus.Completed, "Rent share",                 2);
            AddTx(michaelChecking.Id,  michaelSavings.Id, 1_000m,  TransactionType.Transfer,   TransactionStatus.Completed, "Savings top-up",             1);
            AddTx(michaelChecking.Id,  emmaChecking.Id,   250m,    TransactionType.Transfer,   TransactionStatus.Completed, "Weekend trip split",         3);
            AddTx(michaelChecking.Id,  null,              60m,     TransactionType.Withdrawal, TransactionStatus.Completed, "ATM cash",                   4);

            
            AddTx(null,                emmaChecking.Id,   2_800m,  TransactionType.Deposit,    TransactionStatus.Completed, "Monthly salary",             31);
            AddTx(null,                emmaChecking.Id,   2_800m,  TransactionType.Deposit,    TransactionStatus.Completed, "Monthly salary",             1);
            AddTx(emmaChecking.Id,     emmaSavings.Id,    500m,    TransactionType.Transfer,   TransactionStatus.Completed, "Savings",                    2);
            AddTx(emmaChecking.Id,     null,              85.00m,  TransactionType.Payment,    TransactionStatus.Completed, "Gym membership",             10);
            AddTx(emmaChecking.Id,     null,              340m,    TransactionType.Payment,    TransactionStatus.Completed, "Flight to Paris",            14);
            AddTx(emmaChecking.Id,     null,              40.00m,  TransactionType.Withdrawal, TransactionStatus.Completed, "Cash",                       5);

            
            AddTx(null,                jamesChecking.Id,  1_000m,  TransactionType.Deposit,    TransactionStatus.Completed, "Initial deposit",            80);
            AddTx(jamesChecking.Id,    null,              150m,    TransactionType.Payment,    TransactionStatus.Completed, "Phone bill",                 5);
            AddTx(jamesChecking.Id,    null,              55m,     TransactionType.Withdrawal, TransactionStatus.Completed, "ATM",                        3);

            db.Transactions.AddRange(txns);
            db.SaveChanges();

            
            var sarahMortgage = new Loan
            {
                UserId = sarah.Id, LoanType = LoanType.Mortgage, LoanStatus = LoanStatus.Active,
                Principal = 250_000m, InterestRate = 3.75m, TermMonths = 360,
                MonthlyPayment = 1_157.79m, TotalAmount = 416_804.40m, RemainingAmount = 398_200.00m,
                DisbursedAt = sarah.CreatedAt.AddMonths(2), DueDate = sarah.CreatedAt.AddMonths(362),
                CreatedAt = sarah.CreatedAt.AddMonths(2)
            };
            var michaelAuto = new Loan
            {
                UserId = michael.Id, LoanType = LoanType.Auto, LoanStatus = LoanStatus.Active,
                Principal = 28_000m, InterestRate = 4.99m, TermMonths = 60,
                MonthlyPayment = 528.39m, TotalAmount = 31_703.40m, RemainingAmount = 24_100.00m,
                DisbursedAt = michael.CreatedAt.AddMonths(1), DueDate = michael.CreatedAt.AddMonths(61),
                CreatedAt = michael.CreatedAt.AddMonths(1)
            };
            var emmaPersonal = new Loan
            {
                UserId = emma.Id, LoanType = LoanType.Personal, LoanStatus = LoanStatus.Active,
                Principal = 8_000m, InterestRate = 7.50m, TermMonths = 36,
                MonthlyPayment = 248.60m, TotalAmount = 8_949.60m, RemainingAmount = 6_200.00m,
                DisbursedAt = emma.CreatedAt.AddMonths(1), DueDate = emma.CreatedAt.AddMonths(37),
                CreatedAt = emma.CreatedAt.AddMonths(1)
            };
            var jamesBusiness = new Loan
            {
                UserId = james.Id, LoanType = LoanType.Business, LoanStatus = LoanStatus.Pending,
                Principal = 15_000m, InterestRate = 6.25m, TermMonths = 24,
                MonthlyPayment = 666.23m, TotalAmount = 15_989.52m, RemainingAmount = 15_989.52m,
                CreatedAt = james.CreatedAt.AddDays(10)
            };

            db.Loans.AddRange(sarahMortgage, michaelAuto, emmaPersonal, jamesBusiness);
            db.SaveChanges();

            
            var loanPayments = new List<LoanPayment>();
            for (int i = 0; i < 14; i++)
                loanPayments.Add(new LoanPayment { LoanId = sarahMortgage.Id, Amount = 1_157.79m, PaidAt = now.AddMonths(-(14 - i)), CreatedAt = now.AddMonths(-(14 - i)) });
            for (int i = 0; i < 9; i++)
                loanPayments.Add(new LoanPayment { LoanId = michaelAuto.Id,   Amount = 528.39m,   PaidAt = now.AddMonths(-(9 - i)),  CreatedAt = now.AddMonths(-(9 - i)) });
            for (int i = 0; i < 6; i++)
                loanPayments.Add(new LoanPayment { LoanId = emmaPersonal.Id,  Amount = 248.60m,   PaidAt = now.AddMonths(-(6 - i)),  CreatedAt = now.AddMonths(-(6 - i)) });
            db.LoanPayments.AddRange(loanPayments);
            db.SaveChanges();

            
            db.Beneficiaries.AddRange(
                new Beneficiary { OwnerId = sarah.Id,   BeneficiaryUserId = michael.Id, Nickname = "Michael (friend)", AccountNumber = michaelChkNum, CreatedAt = Past(200) },
                new Beneficiary { OwnerId = sarah.Id,   BeneficiaryUserId = emma.Id,    Nickname = "Emma (cousin)",    AccountNumber = emmaChkNum,    CreatedAt = Past(150) },
                new Beneficiary { OwnerId = michael.Id, BeneficiaryUserId = sarah.Id,   Nickname = "Sarah",            AccountNumber = sarahChkNum,   CreatedAt = Past(180) },
                new Beneficiary { OwnerId = michael.Id, BeneficiaryUserId = emma.Id,    Nickname = "Emma",             AccountNumber = emmaChkNum,    CreatedAt = Past(90)  },
                new Beneficiary { OwnerId = emma.Id,    BeneficiaryUserId = michael.Id, Nickname = "Mike",             AccountNumber = michaelChkNum, CreatedAt = Past(60)  },
                new Beneficiary { OwnerId = james.Id,   BeneficiaryUserId = sarah.Id,   Nickname = "Sarah Mitchell",   AccountNumber = sarahChkNum,   CreatedAt = Past(20)  }
            );
            db.SaveChanges();

            
            db.Notifications.AddRange(
                
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.Transaction, Title = "Salary Received",          Message = "Your account has been credited with $5,200.00.",                   IsRead = true,  ReadAt = Past(29), CreatedAt = Past(30) },
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.Transaction, Title = "Transfer Sent",            Message = "You sent $1,500.00 to your savings account.",                      IsRead = true,  ReadAt = Past(14), CreatedAt = Past(15) },
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.Security,    Title = "New Device Login",         Message = "A new device signed in from New York, US.",                        IsRead = true,  ReadAt = Past(9),  CreatedAt = Past(10) },
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.Loan,        Title = "Mortgage Payment Due",     Message = "Your mortgage payment of $1,157.79 is due in 5 days.",             IsRead = false, CreatedAt = Past(2) },
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.Transaction, Title = "Payment Failed",           Message = "Your payment of $199.00 to Flight booking was declined.",          IsRead = false, CreatedAt = Past(6) },
                new Notification { UserId = sarah.Id, NotificationType = NotificationType.System,      Title = "Account Statement Ready",  Message = "Your December statement is now available for download.",           IsRead = false, CreatedAt = Past(1) },
                
                new Notification { UserId = michael.Id, NotificationType = NotificationType.Transaction, Title = "Freelance Payment",      Message = "You received $4,200.00 from client payment.",                      IsRead = true,  ReadAt = Past(49), CreatedAt = Past(50) },
                new Notification { UserId = michael.Id, NotificationType = NotificationType.Security,    Title = "Card Blocked",           Message = "Your savings Debit card has been blocked. Contact support.",       IsRead = true,  ReadAt = Past(9),  CreatedAt = Past(10) },
                new Notification { UserId = michael.Id, NotificationType = NotificationType.Loan,        Title = "Auto Loan Payment",      Message = "Auto loan payment of $528.39 processed successfully.",            IsRead = false, CreatedAt = Past(1) },
                
                new Notification { UserId = emma.Id, NotificationType = NotificationType.Transaction, Title = "Salary Received",          Message = "Your account has been credited with £2,800.00.",                   IsRead = true,  ReadAt = Past(0),  CreatedAt = Past(1) },
                new Notification { UserId = emma.Id, NotificationType = NotificationType.System,      Title = "KYC Verified",             Message = "Your identity has been successfully verified.",                    IsRead = true,  ReadAt = Past(239), CreatedAt = Past(240) },
                new Notification { UserId = emma.Id, NotificationType = NotificationType.Loan,        Title = "Loan Payment Reminder",    Message = "Personal loan payment of £248.60 due in 3 days.",                 IsRead = false, CreatedAt = Past(0) },
                
                new Notification { UserId = james.Id, NotificationType = NotificationType.System,     Title = "Welcome to DigitalBank",   Message = "Your account has been created. Complete KYC to unlock features.", IsRead = true,  ReadAt = Past(79), CreatedAt = Past(80) },
                new Notification { UserId = james.Id, NotificationType = NotificationType.Security,   Title = "KYC Pending",              Message = "Please complete identity verification to access all features.",     IsRead = false, CreatedAt = Past(5) }
            );
            db.SaveChanges();

            
            var ticket1 = new SupportTicket
            {
                UserId = sarah.Id, TicketNumber = TicketNum(),
                Subject = "Card transaction dispute - $199 flight booking",
                Category = "Dispute", TicketStatus = TicketStatus.InProgress,
                CreatedAt = Past(6)
            };
            var ticket2 = new SupportTicket
            {
                UserId = michael.Id, TicketNumber = TicketNum(),
                Subject = "Savings card blocked unexpectedly",
                Category = "Card", TicketStatus = TicketStatus.Resolved,
                ResolvedAt = Past(3), CreatedAt = Past(10)
            };
            var ticket3 = new SupportTicket
            {
                UserId = emma.Id, TicketNumber = TicketNum(),
                Subject = "Question about personal loan early repayment",
                Category = "Loans", TicketStatus = TicketStatus.Open,
                CreatedAt = Past(1)
            };
            var ticket4 = new SupportTicket
            {
                UserId = james.Id, TicketNumber = TicketNum(),
                Subject = "How to complete KYC verification?",
                Category = "Account", TicketStatus = TicketStatus.Closed,
                ResolvedAt = Past(60), CreatedAt = Past(70)
            };
            db.SupportTickets.AddRange(ticket1, ticket2, ticket3, ticket4);
            db.SaveChanges();

            
            db.SupportMessages.AddRange(
                
                new SupportMessage { TicketId = ticket1.Id, SenderId = sarah.Id,   Message = "Hi, my flight booking payment of $199 was declined but the money was deducted. Reference: TXN-FLIGHT001. Please help.",            IsFromAgent = false, CreatedAt = ticket1.CreatedAt },
                new SupportMessage { TicketId = ticket1.Id, SenderId = admin.Id,   Message = "Hello Sarah, thank you for reaching out. I can see the transaction in question. The amount was pre-authorized but not captured. It will be released within 3-5 business days. I'm investigating further.",  IsFromAgent = true, CreatedAt = ticket1.CreatedAt.AddHours(2) },
                new SupportMessage { TicketId = ticket1.Id, SenderId = sarah.Id,   Message = "Thank you for the quick response. Should I take any other action?",                                                                 IsFromAgent = false, CreatedAt = ticket1.CreatedAt.AddHours(4) },
                new SupportMessage { TicketId = ticket1.Id, SenderId = admin.Id,   Message = "No action needed from your side. We'll notify you once the release is confirmed. Case reference: DSP-2024-001.",                   IsFromAgent = true, CreatedAt = ticket1.CreatedAt.AddHours(5) },
                
                new SupportMessage { TicketId = ticket2.Id, SenderId = michael.Id, Message = "My savings debit card stopped working this morning. I didn't request a block. Please urgently unblock it.",                        IsFromAgent = false, CreatedAt = ticket2.CreatedAt },
                new SupportMessage { TicketId = ticket2.Id, SenderId = admin.Id,   Message = "Hello Michael, our fraud detection flagged unusual activity on the card. For your security, we temporarily blocked it. I've reviewed the transactions and they appear legitimate. I'll unblock it now.",      IsFromAgent = true, CreatedAt = ticket2.CreatedAt.AddHours(1) },
                new SupportMessage { TicketId = ticket2.Id, SenderId = michael.Id, Message = "Thank you! The card is working again.",                                                                                             IsFromAgent = false, CreatedAt = Past(5) },
                
                new SupportMessage { TicketId = ticket3.Id, SenderId = emma.Id,    Message = "I'd like to know if there's a penalty for paying off my personal loan early. I might be able to clear it in 6 months.",           IsFromAgent = false, CreatedAt = ticket3.CreatedAt },
                
                new SupportMessage { TicketId = ticket4.Id, SenderId = james.Id,   Message = "How do I complete the KYC process? I've uploaded my ID but the status still shows unverified.",                                    IsFromAgent = false, CreatedAt = ticket4.CreatedAt },
                new SupportMessage { TicketId = ticket4.Id, SenderId = admin.Id,   Message = "Hi James! KYC verification takes 2-3 business days after document submission. Your documents are under review. We'll email you once verified.",                                                               IsFromAgent = true, CreatedAt = ticket4.CreatedAt.AddHours(3) },
                new SupportMessage { TicketId = ticket4.Id, SenderId = james.Id,   Message = "Got it, thanks!",                                                                                                                  IsFromAgent = false, CreatedAt = ticket4.CreatedAt.AddDays(1) }
            );
            db.SaveChanges();

            
            db.UserCurrencies.AddRange(
                new UserCurrency { UserId = sarah.Id,   CurrencyId = usd.Id, IsDefault = true  },
                new UserCurrency { UserId = sarah.Id,   CurrencyId = eur.Id, IsDefault = false },
                new UserCurrency { UserId = sarah.Id,   CurrencyId = gbp.Id, IsDefault = false },
                new UserCurrency { UserId = michael.Id, CurrencyId = usd.Id, IsDefault = true  },
                new UserCurrency { UserId = michael.Id, CurrencyId = eur.Id, IsDefault = false },
                new UserCurrency { UserId = michael.Id, CurrencyId = jpy.Id, IsDefault = false },
                new UserCurrency { UserId = emma.Id,    CurrencyId = gbp.Id, IsDefault = true  },
                new UserCurrency { UserId = emma.Id,    CurrencyId = eur.Id, IsDefault = false },
                new UserCurrency { UserId = james.Id,   CurrencyId = usd.Id, IsDefault = true  },
                new UserCurrency { UserId = admin.Id,   CurrencyId = usd.Id, IsDefault = true  },
                new UserCurrency { UserId = admin.Id,   CurrencyId = eur.Id, IsDefault = false },
                new UserCurrency { UserId = admin.Id,   CurrencyId = gbp.Id, IsDefault = false }
            );
            db.SaveChanges();

            
            db.StandingOrders.AddRange(
                new StandingOrder
                {
                    AccountId = sarahChecking.Id, ToAccountNumber = sarahSavNum,
                    Amount = 1_500m, Description = "Monthly savings sweep",
                    Frequency = StandingOrderFrequency.Monthly,
                    StartDate = now.AddMonths(-12).Date, NextRunDate = now.AddDays(15).Date,
                    IsActive = true, CreatedAt = Past(360)
                },
                new StandingOrder
                {
                    AccountId = sarahChecking.Id, ToAccountNumber = "GB29NWBK60161331926819",
                    Amount = 1_200m, Description = "Rent payment",
                    Frequency = StandingOrderFrequency.Monthly,
                    StartDate = now.AddMonths(-10).Date, NextRunDate = now.AddDays(2).Date,
                    IsActive = true, CreatedAt = Past(300)
                },
                new StandingOrder
                {
                    AccountId = michaelChecking.Id, ToAccountNumber = michaelSavNum,
                    Amount = 1_000m, Description = "Savings top-up",
                    Frequency = StandingOrderFrequency.Monthly,
                    StartDate = now.AddMonths(-8).Date, NextRunDate = now.AddDays(20).Date,
                    IsActive = true, CreatedAt = Past(240)
                },
                new StandingOrder
                {
                    AccountId = emmaChecking.Id, ToAccountNumber = emmaSavNum,
                    Amount = 500m, Description = "Weekly savings",
                    Frequency = StandingOrderFrequency.Weekly,
                    StartDate = now.AddMonths(-3).Date, NextRunDate = now.AddDays(5).Date,
                    IsActive = true, CreatedAt = Past(90)
                }
            );
            db.SaveChanges();

            
            db.UserDevices.AddRange(
                
                new UserDevice { UserId = sarah.Id,   DeviceName = "Sarah's iPhone 15 Pro", DeviceType = DeviceType.Mobile,  IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(0),  CreatedAt = Past(400) },
                new UserDevice { UserId = sarah.Id,   DeviceName = "MacBook Pro 16\"",       DeviceType = DeviceType.Desktop, IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(1),  CreatedAt = Past(300) },
                new UserDevice { UserId = sarah.Id,   DeviceName = "iPad Air",               DeviceType = DeviceType.Tablet,  IpAddress = Ip(), IsTrusted = false, LastLoginAt = Past(40), CreatedAt = Past(40)  },
                
                new UserDevice { UserId = michael.Id, DeviceName = "Pixel 8 Pro",            DeviceType = DeviceType.Mobile,  IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(0),  CreatedAt = Past(320) },
                new UserDevice { UserId = michael.Id, DeviceName = "Dell XPS 15",             DeviceType = DeviceType.Desktop, IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(2),  CreatedAt = Past(310) },
                
                new UserDevice { UserId = emma.Id,    DeviceName = "Samsung Galaxy S24",      DeviceType = DeviceType.Mobile,  IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(0),  CreatedAt = Past(270) },
                new UserDevice { UserId = emma.Id,    DeviceName = "Surface Pro",              DeviceType = DeviceType.Tablet,  IpAddress = Ip(), IsTrusted = false, LastLoginAt = Past(14), CreatedAt = Past(14)  },
                
                new UserDevice { UserId = james.Id,   DeviceName = "iPhone 13",               DeviceType = DeviceType.Mobile,  IpAddress = Ip(), IsTrusted = true,  LastLoginAt = Past(0),  CreatedAt = Past(85)  },
                
                new UserDevice { UserId = admin.Id,   DeviceName = "Admin MacBook Air",       DeviceType = DeviceType.Desktop, IpAddress = "10.0.0.1", IsTrusted = true, LastLoginAt = Past(0), CreatedAt = Past(540) }
            );
            db.SaveChanges();

            
            db.AuditLogs.AddRange(
                
                new AuditLog { UserId = sarah.Id,   Action = "LOGIN",            IpAddress = Ip(), Details = "Successful login from New York, US",          CreatedAt = Past(0)   },
                new AuditLog { UserId = sarah.Id,   Action = "TRANSFER",         IpAddress = Ip(), Details = "Transferred $1,500 to savings account",        CreatedAt = Past(15)  },
                new AuditLog { UserId = sarah.Id,   Action = "CARD_PAYMENT",     IpAddress = Ip(), Details = "Payment of $230.50 at Whole Foods Market",      CreatedAt = Past(3)   },
                new AuditLog { UserId = sarah.Id,   Action = "PASSWORD_CHANGED", IpAddress = Ip(), Details = "Password changed successfully",                 CreatedAt = Past(120) },
                new AuditLog { UserId = sarah.Id,   Action = "DEVICE_ADDED",     IpAddress = Ip(), Details = "New device registered: MacBook Pro 16\"",       CreatedAt = Past(300) },
                
                new AuditLog { UserId = michael.Id, Action = "LOGIN",            IpAddress = Ip(), Details = "Successful login from San Francisco, US",       CreatedAt = Past(0)   },
                new AuditLog { UserId = michael.Id, Action = "TRANSFER",         IpAddress = Ip(), Details = "Transferred $1,000 to savings",                 CreatedAt = Past(1)   },
                new AuditLog { UserId = michael.Id, Action = "CARD_BLOCKED",     IpAddress = Ip(), Details = "Savings debit card temporarily blocked",         CreatedAt = Past(10)  },
                new AuditLog { UserId = michael.Id, Action = "LOGIN_FAILED",     IpAddress = Ip(), Details = "Failed login attempt — incorrect password",      CreatedAt = Past(15)  },
                
                new AuditLog { UserId = emma.Id,    Action = "LOGIN",            IpAddress = Ip(), Details = "Successful login from Manchester, UK",           CreatedAt = Past(0)   },
                new AuditLog { UserId = emma.Id,    Action = "KYC_SUBMITTED",    IpAddress = Ip(), Details = "KYC documents submitted for review",             CreatedAt = Past(250) },
                new AuditLog { UserId = emma.Id,    Action = "KYC_VERIFIED",     IpAddress = Ip(), Details = "KYC verification completed by admin",            CreatedAt = Past(240) },
                
                new AuditLog { UserId = james.Id,   Action = "REGISTER",         IpAddress = Ip(), Details = "New user account created",                       CreatedAt = Past(85)  },
                new AuditLog { UserId = james.Id,   Action = "LOGIN",            IpAddress = Ip(), Details = "Successful login from Miami, US",                 CreatedAt = Past(0)   },
                
                new AuditLog { UserId = admin.Id,   Action = "ADMIN_LOGIN",      IpAddress = "10.0.0.1", Details = "Admin login from internal network",        CreatedAt = Past(0)   },
                new AuditLog { UserId = admin.Id,   Action = "KYC_APPROVED",     IpAddress = "10.0.0.1", Details = "Approved KYC for Emma Williams (ID: 3)",   CreatedAt = Past(240) },
                new AuditLog { UserId = admin.Id,   Action = "TICKET_RESOLVED",  IpAddress = "10.0.0.1", Details = "Support ticket resolved for Michael Chen", CreatedAt = Past(3)   }
            );
            db.SaveChanges();
        }
    }
}
