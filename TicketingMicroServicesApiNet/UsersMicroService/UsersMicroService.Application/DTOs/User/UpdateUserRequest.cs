namespace UsersMicroService.Application.DTOs.User;

public record UpdateUserRequest(
    string Username,
    string FullName,
    string Email,
    string? CurrentPassword,
    string? NewPassword
);
