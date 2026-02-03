using UsersMicroService.Application.DTOs.User;

namespace UsersMicroService.Application.DTOs.Auth;

public record AuthenticationResultDTO(
    UserDTO User,
    string Token
);
