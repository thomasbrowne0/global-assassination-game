using GlobalAssassination.Core.Models;

namespace GlobalAssassination.Core.Interfaces;

public interface IAuthService
{
    Task<(User user, string token, string refreshToken)> LoginAsync(string email, string password);
    Task<(User user, string token, string refreshToken)> RegisterAsync(string email, string password, string username, string? firstName = null, string? lastName = null);
    Task<(string token, string refreshToken)> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(string refreshToken);
    Task<bool> VerifyEmailAsync(string userId, string token);
    Task<bool> ResetPasswordAsync(string email);
    Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    string GenerateJwtToken(User user);
    string GenerateRefreshToken();
    bool ValidatePassword(string password, string passwordHash);
    string HashPassword(string password);
}
