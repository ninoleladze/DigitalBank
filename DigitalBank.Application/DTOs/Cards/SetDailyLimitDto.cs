namespace DigitalBank.Application.DTOs.Cards
{
    public class SetDailyLimitDto
    {
        public int CardId { get; set; }
        public decimal DailyLimit { get; set; }
    }
}
