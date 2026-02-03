using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersMicroService.Domain.Entities;
using UsersMicroService.Application.DTOs.User;
using UsersMicroService.Application.Interfaces.Persistence;

namespace UsersMicroService.Api.Controllers;

[Route("api/[controller]")]
public class UsersController : BaseApiController
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Agent,Customer")]
    public async Task<IActionResult> GetAll([FromQuery] UsersMicroService.Domain.Enums.UserRole? role)
    {
        System.Collections.Generic.IEnumerable<User> users;
        
        if (role.HasValue)
        {
            users = await _userRepository.GetByRoleAsync(role.Value);
        }
        else
        {
            users = await _userRepository.GetAllAsync();
        }
        
        return Ok(users.Select(UserDTO.FromEntity));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            // Fallback to Sub if NameIdentifier is not set
            userIdClaim = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        }

        if (int.TryParse(userIdClaim, out int userId))
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                return Ok(UserDTO.FromEntity(user));
            }
        }

        return NotFound(new { message = "User not found" });
    }

    [HttpPut("me")]
    [Authorize]
    public IActionResult UpdateProfile([FromBody] UpdateUserRequest updateDto)
    {
        // Logic to be implemented in Application layer or AuthService
        return Ok(new { message = "Profile update logic placeholder" });
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(UserDTO.FromEntity(user));
    }
}
