using DigitalBank.Application.DTOs.Cards;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Cards
{
    public interface ICardService
    {
        Result<GetCardDto> IssueCard(int userId, IssueCardDto req);
        Result<List<GetCardDto>> GetMyCards(int userId);
        Result<GetCardDto> GetCardById(int userId, int cardId);
        Result<string> ActivateCard(int userId, int cardId);
        Result<string> BlockCard(int userId, int cardId);
        Result<string> UnblockCard(int userId, int cardId);
        Result<string> SetDailyLimit(int userId, SetDailyLimitDto req);
    }
}
