using TicketsMicroService.Domain.Enums;

namespace TicketsMicroService.Application.DTOs.Ticket;

public class TicketDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    
    public int CreatorId { get; set; }
    public string CreatorName { get; set; } = "Unknown";
    public string CreatorEmail { get; set; } = string.Empty;
    
    public int? AssignedAgentId { get; set; }
    public string AssignedAgentName { get; set; } = "Not Assigned";
    public string AssignedAgentEmail { get; set; } = string.Empty;

    public List<TicketAttachmentDTO> Attachments { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class TicketAttachmentDTO
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string UploaderName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
