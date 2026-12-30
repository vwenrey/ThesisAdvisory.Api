namespace ThesisAdvisory.Api.DTOs;

public record RegisterRequest(string FullName, string Email, string Password, string? Role);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, DateTime ExpiresAtUtc, Guid UserId, string FullName, string Email, string Role);