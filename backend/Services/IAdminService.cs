using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public interface IAdminService
{
    LoginResponse Authenticate(LoginRequest request);
    bool ValidateToken(string? token);
}



