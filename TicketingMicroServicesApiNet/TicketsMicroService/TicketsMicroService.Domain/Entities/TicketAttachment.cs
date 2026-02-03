using TicketsMicroService.Domain.Common;

namespace TicketsMicroService.Domain.Entities;

public class TicketAttachment : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Url { get; set; } = string.Empty;
    public string PublicId { get; set; } = string.Empty;

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public int UploaderId { get; set; }
    // User navigation removed
}
