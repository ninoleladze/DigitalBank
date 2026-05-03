namespace DigitalBank.Application.DTOs.Loans
{
    public class GetLoanPaymentDto
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
