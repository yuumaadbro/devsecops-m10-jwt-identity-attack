namespace VulnerableJwtApi.Models;

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn,
    string Role);
