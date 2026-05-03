namespace DigitalBank.Application.DTOs.Cards
{
    public class GetCardDto
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string CardType { get; set; }
        public string CardStatus { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsVirtual { get; set; }
    }
}
