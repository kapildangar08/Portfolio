namespace Portfolio.Api.Models;

public record ContactRequest(
    string Name,
    string Email,
    string Message,
    string? Phone = null);

public record ContactResponse(
    string Message);

public record ContactSubmission(
    int Id,
    string Name,
    string Email,
    string Message,
    string? Phone,
    DateTime SubmittedAt,
    string Status = "Pending");

public record UpdateContactStatusRequest(
    int Id,
    string Status);


