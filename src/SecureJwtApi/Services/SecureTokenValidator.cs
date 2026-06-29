using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SecureJwtApi.Models;

namespace SecureJwtApi.Services;

public sealed class SecureTokenValidator
{
    private const string ExpectedAlgorithm = "HS256";

    private readonly string _secret;
    private readonly string _issuer;
    private readonly string _audience;

    public SecureTokenValidator()
        : this(TokenService.DefaultSecret, TokenService.DefaultIssuer, TokenService.DefaultAudience)
    {
    }

    public SecureTokenValidator(IConfiguration configuration)
        : this(
            configuration["Jwt:Secret"] ?? TokenService.DefaultSecret,
            configuration["Jwt:Issuer"] ?? TokenService.DefaultIssuer,
            configuration["Jwt:Audience"] ?? TokenService.DefaultAudience)
    {
    }

    private SecureTokenValidator(
        string secret,
        string issuer,
        string audience)
    {
        _secret = secret;
        _issuer = issuer;
        _audience = audience;
    }

    public bool TryValidate(string token, out UserInfo? userInfo, out string reason)
    {
        userInfo = null;
        reason = string.Empty;

        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            reason = "El token no tiene la estructura header.payload.signature.";
            return false;
        }

        try
        {
            using var header = JsonDocument.Parse(Base64UrlDecode(parts[0]));
            using var payload = JsonDocument.Parse(Base64UrlDecode(parts[1]));

            var algorithm = GetString(header.RootElement, "alg");
            if (!string.Equals(algorithm, ExpectedAlgorithm, StringComparison.Ordinal))
            {
                reason = $"Algoritmo JWT no permitido. Esperado: {ExpectedAlgorithm}.";
                return false;
            }

            if (!IsSignatureValid(parts[0], parts[1], parts[2]))
            {
                reason = "Firma JWT no valida. El payload pudo haber sido manipulado.";
                return false;
            }

            var root = payload.RootElement;
            var issuer = GetString(root, "iss");
            var audience = GetString(root, "aud");
            var username = GetString(root, "sub") ?? GetString(root, "name");
            var role = GetString(root, "role");
            var expiresAt = GetUnixTime(root, "exp");
            var notBefore = GetUnixTime(root, "nbf");

            if (!string.Equals(issuer, _issuer, StringComparison.Ordinal))
            {
                reason = "Issuer JWT no valido.";
                return false;
            }

            if (!string.Equals(audience, _audience, StringComparison.Ordinal))
            {
                reason = "Audience JWT no valida.";
                return false;
            }

            if (expiresAt is null || expiresAt <= DateTimeOffset.UtcNow)
            {
                reason = "Token JWT expirado o sin claim exp.";
                return false;
            }

            if (notBefore is not null && notBefore > DateTimeOffset.UtcNow.AddSeconds(30))
            {
                reason = "Token JWT aun no valido segun nbf.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(role))
            {
                reason = "Token JWT sin identidad o rol.";
                return false;
            }

            userInfo = new UserInfo(username, role, issuer!, audience!, expiresAt);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            reason = "El token no puede decodificarse como JWT.";
            return false;
        }
    }

    private bool IsSignatureValid(string encodedHeader, string encodedPayload, string encodedSignature)
    {
        var signingInput = $"{encodedHeader}.{encodedPayload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
        var expected = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
        var actual = Base64UrlDecode(encodedSignature);

        return actual.Length == expected.Length &&
               CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static string? GetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }

    private static DateTimeOffset? GetUnixTime(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetInt64(out var number) => DateTimeOffset.FromUnixTimeSeconds(number),
            JsonValueKind.String when long.TryParse(value.GetString(), out var number) => DateTimeOffset.FromUnixTimeSeconds(number),
            _ => null
        };
    }

    private static byte[] Base64UrlDecode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded += (padded.Length % 4) switch
        {
            0 => string.Empty,
            2 => "==",
            3 => "=",
            _ => throw new FormatException("Base64Url invalido.")
        };

        return Convert.FromBase64String(padded);
    }
}
