using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class Loan : BaseEntity
    {
        public int UserId { get; set; }
        public LoanType LoanType { get; set; }
        public LoanStatus LoanStatus { get; set; } = LoanStatus.Pending;
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime? DisbursedAt { get; set; }
        public DateTime? DueDate { get; set; }

        
        public User User { get; set; }

        
        public List<LoanPayment> Payments { get; set; } = new();
    }
}
