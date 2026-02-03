using System;
using UsersMicroService.Domain.Entities;
using UsersMicroService.Domain.Enums;

namespace UsersMicroService.Application.DTOs.User;

public record UserDTO(
    int Id,
    string Username,
    string Email,
    string FullName,
    UserRole Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
)
{
    public static UserDTO FromEntity(UsersMicroService.Domain.Entities.User user)
    {
        return new UserDTO(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.Role,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt
        );
    }
}
