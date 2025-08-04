using Microsoft.AspNetCore.Mvc;
using GlobalAssassination.Core.Interfaces;
using GlobalAssassination.API.DTOs;

namespace GlobalAssassination.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(
            request.Email, 
            request.Password, 
            request.Username, 
            request.FirstName, 
            request.LastName);

        if (result.user == null)
        {
            return BadRequest(new { message = "User with this email or username already exists" });
        }

        return Ok(new
        {
            user = new
            {
                id = result.user.Id,
                email = result.user.Email,
                username = result.user.Username,
                firstName = result.user.FirstName,
                lastName = result.user.LastName
            },
            token = result.token,
            refreshToken = result.refreshToken
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Email, request.Password);

        if (result.user == null)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        return Ok(new
        {
            user = new
            {
                id = result.user.Id,
                email = result.user.Email,
                username = result.user.Username,
                firstName = result.user.FirstName,
                lastName = result.user.LastName
            },
            token = result.token,
            refreshToken = result.refreshToken
        });
    }
}
