namespace DigitalBank.Application.DTOs.Admin
{
    public class GetAdminStatsDto
    {
        public int TotalUsers { get; set; }
        public int PendingKyc { get; set; }
        public int TotalAccounts { get; set; }
        public decimal TotalBalance { get; set; }
        public int ActiveLoans { get; set; }
        public int PendingLoans { get; set; }
        public decimal TotalLoanOutstanding { get; set; }
        public int OpenTickets { get; set; }
    }
}
