using DigitalBank.Application.DTOs.Cards;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Cards
{
    public class CardService : ICardService
    {
        private readonly ICardRepository _cardRepo;
        private readonly IAccountRepository _accountRepo;

        public CardService(ICardRepository cardRepo, IAccountRepository accountRepo)
        {
            _cardRepo = cardRepo;
            _accountRepo = accountRepo;
        }

        public Result<GetCardDto> IssueCard(int userId, IssueCardDto req)
        {
            var account = _accountRepo.GetById(req.AccountId);

            if (account == null || account.IsDeleted)
                return Result<GetCardDto>.NotFound("Account not found.");

            if (account.UserId != userId)
                return Result<GetCardDto>.Forbidden("This is not your account.");

            if (account.AccountStatus != AccountStatus.Active)
                return Result<GetCardDto>.BadRequest("Account is not active.");

            var rng = new Random();
            var card = new Card
            {
                AccountId = req.AccountId,
                CardNumber = GenerateCardNumber(),
                CardHolderName = $"CARD HOLDER",
                CardType = req.CardType,
                IsVirtual = req.IsVirtual,
                ExpiryDate = DateTime.UtcNow.AddYears(4),
                Cvv = BCrypt.Net.BCrypt.HashPassword(rng.Next(100, 999).ToString()),
                CreditLimit = req.CardType == CardType.Credit ? 5000 : null
            };

            _cardRepo.Add(card);
            _cardRepo.SaveChanges();

            return Result<GetCardDto>.Created(MapToDto(card));
        }

        public Result<List<GetCardDto>> GetMyCards(int userId)
        {
            var cards = _cardRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetCardDto>>.Ok(cards);
        }

        public Result<GetCardDto> GetCardById(int userId, int cardId)
        {
            var card = _cardRepo.GetById(cardId);

            if (card == null || card.IsDeleted)
                return Result<GetCardDto>.NotFound("Card not found.");

            if (card.Account.UserId != userId)
                return Result<GetCardDto>.Forbidden("This is not your card.");

            return Result<GetCardDto>.Ok(MapToDto(card));
        }

        public Result<string> ActivateCard(int userId, int cardId)
        {
            var card = _cardRepo.GetById(cardId);

            if (card == null || card.IsDeleted)
                return Result<string>.NotFound("Card not found.");

            if (card.Account.UserId != userId)
                return Result<string>.Forbidden("This is not your card.");

            if (card.CardStatus != CardStatus.Inactive)
                return Result<string>.BadRequest("Card is not in inactive state.");

            card.CardStatus = CardStatus.Active;
            card.UpdatedAt = DateTime.UtcNow;

            _cardRepo.SaveChanges();

            return Result<string>.Ok("Card activated successfully.");
        }

        public Result<string> BlockCard(int userId, int cardId)
        {
            var card = _cardRepo.GetById(cardId);

            if (card == null || card.IsDeleted)
                return Result<string>.NotFound("Card not found.");

            if (card.Account.UserId != userId)
                return Result<string>.Forbidden("This is not your card.");

            if (card.CardStatus == CardStatus.Blocked)
                return Result<string>.BadRequest("Card is already blocked.");

            card.CardStatus = CardStatus.Blocked;
            card.UpdatedAt = DateTime.UtcNow;

            _cardRepo.SaveChanges();

            return Result<string>.Ok("Card blocked successfully.");
        }

        public Result<string> UnblockCard(int userId, int cardId)
        {
            var card = _cardRepo.GetById(cardId);

            if (card == null || card.IsDeleted)
                return Result<string>.NotFound("Card not found.");

            if (card.Account.UserId != userId)
                return Result<string>.Forbidden("This is not your card.");

            if (card.CardStatus != CardStatus.Blocked)
                return Result<string>.BadRequest("Card is not blocked.");

            card.CardStatus = CardStatus.Active;
            card.UpdatedAt = DateTime.UtcNow;

            _cardRepo.SaveChanges();

            return Result<string>.Ok("Card unblocked successfully.");
        }

        public Result<string> SetDailyLimit(int userId, SetDailyLimitDto req)
        {
            var card = _cardRepo.GetById(req.CardId);

            if (card == null || card.IsDeleted)
                return Result<string>.NotFound("Card not found.");

            if (card.Account.UserId != userId)
                return Result<string>.Forbidden("This is not your card.");

            if (req.DailyLimit <= 0)
                return Result<string>.BadRequest("Daily limit must be greater than zero.");

            card.DailyLimit = req.DailyLimit;
            card.UpdatedAt = DateTime.UtcNow;

            _cardRepo.SaveChanges();

            return Result<string>.Ok("Daily limit updated.");
        }

        private static GetCardDto MapToDto(Card c) => new()
        {
            Id = c.Id,
            CardNumber = MaskCardNumber(c.CardNumber),
            CardHolderName = c.CardHolderName,
            CardType = c.CardType.ToString(),
            CardStatus = c.CardStatus.ToString(),
            ExpiryDate = c.ExpiryDate,
            DailyLimit = c.DailyLimit,
            CreditLimit = c.CreditLimit,
            IsVirtual = c.IsVirtual
        };

        private static string MaskCardNumber(string number) =>
            $"**** **** **** {number[^4..]}";

        private static string GenerateCardNumber() =>
            string.Concat(Enumerable.Range(0, 16).Select(_ => Random.Shared.Next(0, 10).ToString()));
    }
}
