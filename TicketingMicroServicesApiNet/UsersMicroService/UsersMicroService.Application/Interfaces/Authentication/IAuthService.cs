using System.Threading.Tasks;
using UsersMicroService.Application.DTOs.Auth;

namespace UsersMicroService.Application.Interfaces.Authentication;

public interface IAuthService
{
    Task<AuthenticationResultDTO> LoginAsync(LoginRequest loginRequest);
    Task<AuthenticationResultDTO> RegisterAsync(RegisterRequest registerRequest);
}
