using System.Collections.Generic;
using System.Threading.Tasks;
using AuditLogsMicroService.Domain.Entities;

namespace AuditLogsMicroService.Application.Interfaces.Persistence;

public interface IAuditLogRepository
{
    Task<IEnumerable<AuditLog>> GetAllAsync();
    Task<AuditLog?> GetByIdAsync(int id);
    Task AddAsync(AuditLog auditLog);
    Task SaveChangesAsync();
}
