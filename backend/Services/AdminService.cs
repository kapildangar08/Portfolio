using Portfolio.Api.Models;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Api.Services;

public class AdminService : IAdminService
{
    // Admin credentials
    private const string AdminEmail = "kapildangar08@gmail.com";
    private const string AdminPassword = "kapil08dangar@";
    
    // Simple token storage (in production, use JWT or proper session management)
    private static readonly Dictionary<string, DateTime> ValidTokens = new();
    private const int TokenExpiryMinutes = 60;

    public LoginResponse Authenticate(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new LoginResponse(false, null, "Email and password are required.");
        }

        if (request.Email.Equals(AdminEmail, StringComparison.OrdinalIgnoreCase) &&
            request.Password == AdminPassword)
        {
            var token = GenerateToken();
            ValidTokens[token] = DateTime.UtcNow.AddMinutes(TokenExpiryMinutes);
            
            // Clean up expired tokens
            CleanupExpiredTokens();
            
            return new LoginResponse(true, token, "Login successful.");
        }

        return new LoginResponse(false, null, "Invalid email or password.");
    }

    public bool ValidateToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        CleanupExpiredTokens();

        if (ValidTokens.TryGetValue(token, out var expiry))
        {
            if (expiry > DateTime.UtcNow)
            {
                return true;
            }
            else
            {
                ValidTokens.Remove(token);
            }
        }

        return false;
    }

    private string GenerateToken()
    {
        var bytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return Convert.ToBase64String(bytes);
    }

    private void CleanupExpiredTokens()
    {
        var expiredTokens = ValidTokens
            .Where(kvp => kvp.Value <= DateTime.UtcNow)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var token in expiredTokens)
        {
            ValidTokens.Remove(token);
        }
    }
}



