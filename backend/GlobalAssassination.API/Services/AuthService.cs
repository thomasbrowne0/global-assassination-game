using GlobalAssassination.Core.Interfaces;
using GlobalAssassination.Core.Models;
using GlobalAssassination.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace GlobalAssassination.API.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<(User user, string token, string refreshToken)> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return (null!, string.Empty, string.Empty);
        }

        user.LastActiveAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        return (user, token, refreshToken);
    }

    public async Task<(User user, string token, string refreshToken)> RegisterAsync(string email, string password, string username, string? firstName = null, string? lastName = null)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == email || u.Username == username))
        {
            return (null!, string.Empty, string.Empty);
        }

        var user = new User
        {
            Email = email,
            Username = username,
            PasswordHash = HashPassword(password),
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        return (user, token, refreshToken);
    }

    public string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JWT");
        var secretKey = jwtSettings["SecretKey"];
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(secretKey!);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"]!)),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool ValidatePassword(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }

    public async Task<(string token, string refreshToken)> RefreshTokenAsync(string refreshToken)
    {
        // Implementation for refresh token logic
        // For now, return empty strings
        return (string.Empty, string.Empty);
    }

    public async Task<bool> LogoutAsync(string refreshToken)
    {
        // Implementation for logout logic
        return true;
    }

    public async Task<bool> VerifyEmailAsync(string userId, string token)
    {
        // Implementation for email verification
        return true;
    }

    public async Task<bool> ResetPasswordAsync(string email)
    {
        // Implementation for password reset
        return true;
    }

    public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
    {
        // Implementation for password change
        return true;
    }
}
