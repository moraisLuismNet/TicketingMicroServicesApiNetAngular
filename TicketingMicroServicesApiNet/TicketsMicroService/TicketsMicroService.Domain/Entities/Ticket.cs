using TicketsMicroService.Domain.Common;
using TicketsMicroService.Domain.Enums;

namespace TicketsMicroService.Domain.Entities;

public class Ticket : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    
    public int CreatorId { get; set; }
    // User navigation removed as it crosses microservice boundary
    
    public int? AssignedAgentId { get; set; }
    // User navigation removed as it crosses microservice boundary

    public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
}
