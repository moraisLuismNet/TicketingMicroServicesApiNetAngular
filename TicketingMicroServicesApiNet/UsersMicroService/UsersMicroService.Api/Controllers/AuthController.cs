using Microsoft.AspNetCore.Mvc;
using UsersMicroService.Application.DTOs.Auth;
using UsersMicroService.Application.Interfaces.Authentication;

namespace UsersMicroService.Api.Controllers;

[Route("api/[controller]")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest query)
    {
        try
        {
            var result = await _authService.LoginAsync(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest command)
    {
        try
        {
            var result = await _authService.RegisterAsync(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
