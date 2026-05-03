using DigitalBank.Application.DTOs.Support;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Enums;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Support
{
    public class SupportService : ISupportService
    {
        private readonly ISupportRepository _supportRepo;

        public SupportService(ISupportRepository supportRepo) => _supportRepo = supportRepo;

        public Result<GetTicketDto> CreateTicket(int userId, CreateTicketDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Subject))
                return Result<GetTicketDto>.BadRequest("Subject is required.");

            if (string.IsNullOrWhiteSpace(req.Category))
                return Result<GetTicketDto>.BadRequest("Category is required.");

            if (string.IsNullOrWhiteSpace(req.Message))
                return Result<GetTicketDto>.BadRequest("Message is required.");

            var ticket = new SupportTicket
            {
                UserId = userId,
                TicketNumber = _supportRepo.GenerateTicketNumber(),
                Subject = req.Subject,
                Category = req.Category
            };

            _supportRepo.Add(ticket);
            _supportRepo.SaveChanges();

            var message = new SupportMessage
            {
                TicketId = ticket.Id,
                SenderId = userId,
                Message = req.Message,
                IsFromAgent = false
            };

            _supportRepo.AddMessage(message);
            _supportRepo.SaveChanges();

            return Result<GetTicketDto>.Created(MapToDto(ticket));
        }

        public Result<List<GetTicketDto>> GetMyTickets(int userId)
        {
            var tickets = _supportRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetTicketDto>>.Ok(tickets);
        }

        public Result<GetTicketDto> GetTicketById(int userId, int ticketId)
        {
            var ticket = _supportRepo.GetByIdWithMessages(ticketId);

            if (ticket == null || ticket.IsDeleted)
                return Result<GetTicketDto>.NotFound("Ticket not found.");

            if (ticket.UserId != userId)
                return Result<GetTicketDto>.Forbidden("This is not your ticket.");

            return Result<GetTicketDto>.Ok(MapToDto(ticket));
        }

        public Result<string> AddMessage(int userId, AddMessageDto req)
        {
            var ticket = _supportRepo.GetById(req.TicketId);

            if (ticket == null || ticket.IsDeleted)
                return Result<string>.NotFound("Ticket not found.");

            if (ticket.UserId != userId)
                return Result<string>.Forbidden("This is not your ticket.");

            if (ticket.TicketStatus == TicketStatus.Closed)
                return Result<string>.BadRequest("Cannot reply to a closed ticket.");

            if (string.IsNullOrWhiteSpace(req.Message))
                return Result<string>.BadRequest("Message is required.");

            var message = new SupportMessage
            {
                TicketId = ticket.Id,
                SenderId = userId,
                Message = req.Message,
                IsFromAgent = false
            };

            _supportRepo.AddMessage(message);
            _supportRepo.SaveChanges();

            return Result<string>.Ok("Message sent.");
        }

        public Result<string> CloseTicket(int userId, int ticketId)
        {
            var ticket = _supportRepo.GetById(ticketId);

            if (ticket == null || ticket.IsDeleted)
                return Result<string>.NotFound("Ticket not found.");

            if (ticket.UserId != userId)
                return Result<string>.Forbidden("This is not your ticket.");

            if (ticket.TicketStatus == TicketStatus.Closed)
                return Result<string>.BadRequest("Ticket is already closed.");

            ticket.TicketStatus = TicketStatus.Closed;
            ticket.ResolvedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            _supportRepo.SaveChanges();

            return Result<string>.Ok("Ticket closed.");
        }

        private static GetTicketDto MapToDto(SupportTicket t) => new()
        {
            Id = t.Id,
            TicketNumber = t.TicketNumber,
            Subject = t.Subject,
            Category = t.Category,
            TicketStatus = t.TicketStatus.ToString(),
            CreatedAt = t.CreatedAt,
            ResolvedAt = t.ResolvedAt,
            Messages = (t.Messages ?? []).Select(m => new GetMessageDto
            {
                Id = m.Id,
                Message = m.Message,
                IsFromAgent = m.IsFromAgent,
                CreatedAt = m.CreatedAt
            }).ToList()
        };
    }
}
