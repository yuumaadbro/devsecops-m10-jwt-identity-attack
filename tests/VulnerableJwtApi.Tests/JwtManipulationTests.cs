using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using VulnerableJwtApi.Services;

namespace VulnerableJwtApi.Tests;

public sealed class JwtManipulationTests
{
    [Fact]
    public void InsecureValidator_AcceptsManipulatedAdminRole()
    {
        var tokenService = new TokenService();
        var validator = new InsecureTokenValidator();
        var userToken = tokenService.CreateToken("user", "user");

        var manipulatedToken = ChangeRoleWithoutResigning(userToken, "admin");

        var accepted = validator.TryValidate(manipulatedToken, out var userInfo, out var reason);

        Assert.True(accepted, reason);
        Assert.NotNull(userInfo);
        Assert.Equal("user", userInfo.Username);
        Assert.Equal("admin", userInfo.Role);
    }

    private static string ChangeRoleWithoutResigning(string token, string role)
    {
        var parts = token.Split('.');
        var payload = JsonNode.Parse(Base64UrlDecode(parts[1]))!.AsObject();
        payload["role"] = role;

        var manipulatedPayload = JsonSerializer.SerializeToUtf8Bytes(payload);
        return $"{parts[0]}.{Base64UrlEncode(manipulatedPayload)}.{parts[2]}";
    }

    private static string Base64UrlEncode(byte[] value)
    {
        return Convert.ToBase64String(value)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static string Base64UrlDecode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded += (padded.Length % 4) switch
        {
            0 => string.Empty,
            2 => "==",
            3 => "=",
            _ => throw new FormatException("Base64Url invalido.")
        };

        return Encoding.UTF8.GetString(Convert.FromBase64String(padded));
    }
}
