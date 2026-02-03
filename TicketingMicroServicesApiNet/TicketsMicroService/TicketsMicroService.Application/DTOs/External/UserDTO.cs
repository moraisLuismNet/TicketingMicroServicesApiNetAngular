namespace TicketsMicroService.Application.DTOs.External;

public record UserDTO(
    int Id,
    string Username,
    string Email,
    string FullName,
    int Role,
    bool IsActive
);
