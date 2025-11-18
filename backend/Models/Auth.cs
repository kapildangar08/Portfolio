namespace Portfolio.Api.Models;

public record LoginRequest(
    string Email,
    string Password);

public record LoginResponse(
    bool Success,
    string? Token = null,
    string? Message = null);

public record AdminUser(
    string Email,
    string Password);



