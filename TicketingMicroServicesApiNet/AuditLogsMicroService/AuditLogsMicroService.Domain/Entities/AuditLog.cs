using AuditLogsMicroService.Domain.Common;

namespace AuditLogsMicroService.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string EntityName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // Create, Update, Delete
    public int RecordId { get; set; }
    public string OldValues { get; set; } = string.Empty; // JSON
    public string NewValues { get; set; } = string.Empty; // JSON
    
    public int UserId { get; set; }
    // User navigation removed
}
