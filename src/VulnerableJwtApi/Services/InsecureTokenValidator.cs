using System.Text.Json;
using VulnerableJwtApi.Models;

namespace VulnerableJwtApi.Services;

public sealed class InsecureTokenValidator
{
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

            if (!header.RootElement.TryGetProperty("alg", out var algElement) ||
                string.IsNullOrWhiteSpace(algElement.GetString()))
            {
                reason = "El header no declara algoritmo.";
                return false;
            }

            var root = payload.RootElement;
            var username = GetString(root, "sub") ?? GetString(root, "name");
            var role = GetString(root, "role");
            var issuer = GetString(root, "iss") ?? "desconocido";
            var audience = GetString(root, "aud") ?? "desconocido";
            var expiresAt = GetUnixTime(root, "exp");

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(role))
            {
                reason = "El payload no contiene sub/name y role.";
                return false;
            }

            if (expiresAt is not null && expiresAt <= DateTimeOffset.UtcNow)
            {
                reason = "El token esta expirado.";
                return false;
            }

            // Vulnerabilidad intencionada:
            // Este validador confia en los claims decodificados y NO verifica la firma.
            // Un atacante puede cambiar role=user por role=admin y la API aceptara el rol.
            // Este codigo existe solo para un laboratorio local y educativo.
            userInfo = new UserInfo(username, role, issuer, audience, expiresAt);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            reason = "El token no puede decodificarse como JWT.";
            return false;
        }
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
