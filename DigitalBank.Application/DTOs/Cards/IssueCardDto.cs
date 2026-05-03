using DigitalBank.Domain.Enums;

namespace DigitalBank.Application.DTOs.Cards
{
    public class IssueCardDto
    {
        public int AccountId { get; set; }
        public CardType CardType { get; set; }
        public bool IsVirtual { get; set; } = false;
    }
}
