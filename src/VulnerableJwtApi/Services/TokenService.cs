using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace VulnerableJwtApi.Services;

public sealed class TokenService
{
    public const string DefaultIssuer = "DevSecOps.M10.Identity.Lab";
    public const string DefaultAudience = "DevSecOps.M10.LocalApis";
    public const string DefaultSecret = "educational-local-lab-secret-with-enough-entropy-2026";
    public const int DefaultExpirationMinutes = 60;

    private readonly string _secret;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expirationMinutes;

    public TokenService()
        : this(DefaultSecret, DefaultIssuer, DefaultAudience, DefaultExpirationMinutes)
    {
    }

    public TokenService(IConfiguration configuration)
        : this(
            configuration["Jwt:Secret"] ?? DefaultSecret,
            configuration["Jwt:Issuer"] ?? DefaultIssuer,
            configuration["Jwt:Audience"] ?? DefaultAudience,
            int.TryParse(configuration["Jwt:ExpirationMinutes"], out var minutes) ? minutes : DefaultExpirationMinutes)
    {
    }

    private TokenService(
        string secret,
        string issuer,
        string audience,
        int expirationMinutes)
    {
        _secret = secret;
        _issuer = issuer;
        _audience = audience;
        _expirationMinutes = expirationMinutes;
    }

    public string CreateToken(string username, string role, DateTimeOffset? now = null)
    {
        var issuedAt = now ?? DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.AddMinutes(_expirationMinutes);

        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        var payload = new Dictionary<string, object>
        {
            ["sub"] = username,
            ["name"] = username,
            ["role"] = role,
            ["iss"] = _issuer,
            ["aud"] = _audience,
            ["iat"] = issuedAt.ToUnixTimeSeconds(),
            ["nbf"] = issuedAt.ToUnixTimeSeconds(),
            ["exp"] = expiresAt.ToUnixTimeSeconds(),
            ["jti"] = Guid.NewGuid().ToString("N")
        };

        var encodedHeader = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(header));
        var encodedPayload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var signingInput = $"{encodedHeader}.{encodedPayload}";
        var signature = ComputeSignature(signingInput);

        return $"{signingInput}.{signature}";
    }

    private string ComputeSignature(string signingInput)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)));
    }

    private static string Base64UrlEncode(byte[] value)
    {
        return Convert.ToBase64String(value)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
