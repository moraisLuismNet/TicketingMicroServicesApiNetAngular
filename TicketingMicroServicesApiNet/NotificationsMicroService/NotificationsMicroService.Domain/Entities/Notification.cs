using NotificationsMicroService.Domain.Common;

namespace NotificationsMicroService.Domain.Entities;

public class Notification : BaseEntity
{
    public int UserId { get; set; }
    // User navigation removed
    
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending, Sent, Failed
    public string? ErrorMessage { get; set; }
}
