using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;

namespace DigitalBank.Infrastructure.Repositories
{
    public class LoanRepository : Repository<Loan>, ILoanRepository
    {
        public LoanRepository(AppDbContext db) : base(db) { }

        public List<Loan> GetByUserId(int userId) =>
            _db.Loans.Where(l => l.UserId == userId && !l.IsDeleted).ToList();

        public List<LoanPayment> GetPaymentsByLoanId(int loanId) =>
            _db.LoanPayments.Where(p => p.LoanId == loanId).OrderByDescending(p => p.PaidAt).ToList();

        public void AddPayment(LoanPayment payment) => _db.LoanPayments.Add(payment);
    }
}
