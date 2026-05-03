using DigitalBank.Domain.Enums;

namespace DigitalBank.Application.DTOs.Loans
{
    public class ApplyForLoanDto
    {
        public LoanType LoanType { get; set; }
        public decimal PrincipalAmount { get; set; }
        public int TermMonths { get; set; }
    }
}
