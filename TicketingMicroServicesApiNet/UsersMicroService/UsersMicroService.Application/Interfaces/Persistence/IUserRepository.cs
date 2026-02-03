using System.Threading.Tasks;
using UsersMicroService.Domain.Entities;

namespace UsersMicroService.Application.Interfaces.Persistence;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<bool> ExistsByEmailAsync(string email);
    Task<System.Collections.Generic.IEnumerable<User>> GetAllAsync();
    Task<System.Collections.Generic.IEnumerable<User>> GetByRoleAsync(UsersMicroService.Domain.Enums.UserRole role);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
