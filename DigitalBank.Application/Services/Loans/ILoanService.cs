using DigitalBank.Application.DTOs.Loans;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Loans
{
    public interface ILoanService
    {
        Result<GetLoanDto> ApplyForLoan(int userId, ApplyForLoanDto req);
        Result<List<GetLoanDto>> GetMyLoans(int userId);
        Result<GetLoanDto> GetLoanById(int userId, int loanId);
        Result<string> MakeLoanPayment(int userId, MakeLoanPaymentDto req);
        Result<List<GetLoanPaymentDto>> GetLoanPayments(int userId, int loanId);
    }
}
