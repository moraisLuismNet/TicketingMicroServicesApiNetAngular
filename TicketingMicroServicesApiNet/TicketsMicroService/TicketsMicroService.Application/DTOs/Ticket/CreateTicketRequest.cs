using TicketsMicroService.Domain.Enums;

namespace TicketsMicroService.Application.DTOs.Ticket;

public record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority
);
