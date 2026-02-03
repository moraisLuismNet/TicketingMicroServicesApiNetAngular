using System.Threading.Tasks;

namespace NotificationsMicroService.Domain.Interfaces;

public interface IEmailService
{
    Task<(bool Success, string? ErrorMessage)> SendEmailAsync(string to, string subject, string body);
}
