using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    public class LoanPayment : BaseEntity
    {
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        
        public Loan Loan { get; set; }
    }
}
