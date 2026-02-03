using System.Collections.Generic;
using System.Threading.Tasks;
using TicketsMicroService.Domain.Entities;

namespace TicketsMicroService.Application.Interfaces.Persistence;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task<IEnumerable<Ticket>> GetByCreatorIdAsync(int creatorId);
    Task AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task SaveChangesAsync();
}
