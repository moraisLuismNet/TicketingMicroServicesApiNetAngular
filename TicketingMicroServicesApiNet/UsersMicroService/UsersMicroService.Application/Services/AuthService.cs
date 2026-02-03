using System;
using System.Threading.Tasks;
using UsersMicroService.Application.DTOs.Auth;
using UsersMicroService.Application.DTOs.User;
using UsersMicroService.Application.Interfaces.Authentication;
using UsersMicroService.Application.Interfaces.Persistence;
using UsersMicroService.Domain.Entities;

namespace UsersMicroService.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthenticationResultDTO> LoginAsync(LoginRequest loginRequest)
    {
        var user = await _userRepository.GetByEmailAsync(loginRequest.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
        {
            throw new Exception("Invalid credentials");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthenticationResultDTO(UserDTO.FromEntity(user), token);
    }

    public async Task<AuthenticationResultDTO> RegisterAsync(RegisterRequest registerRequest)
    {
        var existing = await _userRepository.ExistsByEmailAsync(registerRequest.Email);
        if (existing)
        {
            throw new Exception("User already exists");
        }

        var user = new User
        {
            Username = registerRequest.Username,
            FullName = registerRequest.FullName,
            Email = registerRequest.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
            Role = Domain.Enums.UserRole.Customer,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthenticationResultDTO(UserDTO.FromEntity(user), token);
    }
}
