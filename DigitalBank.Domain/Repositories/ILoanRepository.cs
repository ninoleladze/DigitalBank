using DigitalBank.Domain.Entities;

namespace DigitalBank.Domain.Repositories
{
    public interface ILoanRepository : IRepository<Loan>
    {
        List<Loan> GetByUserId(int userId);
        List<LoanPayment> GetPaymentsByLoanId(int loanId);
        void AddPayment(LoanPayment payment);
    }
}
