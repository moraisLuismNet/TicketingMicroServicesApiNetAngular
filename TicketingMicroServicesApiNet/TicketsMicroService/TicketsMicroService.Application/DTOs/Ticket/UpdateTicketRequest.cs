using TicketsMicroService.Domain.Enums;

namespace TicketsMicroService.Application.DTOs.Ticket;

public record UpdateTicketRequest(
    string? Title,
    string? Description,
    TicketPriority? Priority,
    TicketStatus? Status,
    int? AssignedAgentId
);
