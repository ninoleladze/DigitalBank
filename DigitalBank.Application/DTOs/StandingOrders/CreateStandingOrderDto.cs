using DigitalBank.Domain.Enums;

namespace DigitalBank.Application.DTOs.StandingOrders
{
    public class CreateStandingOrderDto
    {
        public int AccountId { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public StandingOrderFrequency Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
