namespace DigitalBank.Application.DTOs.Loans
{
    public class MakeLoanPaymentDto
    {
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
    }
}
