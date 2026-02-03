using UsersMicroService.Domain.Entities;

namespace UsersMicroService.Application.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
