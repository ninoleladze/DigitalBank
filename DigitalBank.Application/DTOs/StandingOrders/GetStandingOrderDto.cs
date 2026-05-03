namespace DigitalBank.Application.DTOs.StandingOrders
{
    public class GetStandingOrderDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime NextRunDate { get; set; }
        public bool IsActive { get; set; }
    }
}
