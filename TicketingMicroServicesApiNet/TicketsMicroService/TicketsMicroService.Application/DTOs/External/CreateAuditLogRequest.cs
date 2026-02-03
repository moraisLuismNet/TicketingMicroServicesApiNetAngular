using System;

namespace TicketsMicroService.Application.DTOs.External;

public class CreateAuditLogRequest
{
    public string EntityName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public string OldValues { get; set; } = string.Empty;
    public string NewValues { get; set; } = string.Empty;
    public int UserId { get; set; }
}
