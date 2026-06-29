namespace VulnerableJwtApi.Models;

public sealed record UserInfo(
    string Username,
    string Role,
    string Issuer,
    string Audience,
    DateTimeOffset? ExpiresAt);
