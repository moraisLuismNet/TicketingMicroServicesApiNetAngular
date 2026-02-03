using System.Collections.Generic;
using System.Threading.Tasks;
using NotificationsMicroService.Domain.Entities;

namespace NotificationsMicroService.Application.Interfaces.Persistence;

public interface INotificationRepository
{
    Task<IEnumerable<Notification>> GetAllAsync();
    Task<Notification?> GetByIdAsync(int id);
    Task<IEnumerable<Notification>> GetByUserIdAsync(int userId);
    Task AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);
    Task SaveChangesAsync();
}
