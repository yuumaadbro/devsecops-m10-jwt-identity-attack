using VulnerableJwtApi.Models;
using VulnerableJwtApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<InsecureTokenValidator>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    service = "VulnerableJwtApi",
    purpose = "Laboratorio educativo de validacion debil de JWT",
    warning = "No usar contra sistemas reales"
}));

app.MapPost("/login", (LoginRequest request, TokenService tokenService) =>
{
    var role = request switch
    {
        { Username: "user", Password: "password" } => "user",
        { Username: "admin", Password: "admin123" } => "admin",
        _ => null
    };

    if (role is null)
    {
        return Results.Unauthorized();
    }

    var token = tokenService.CreateToken(request.Username, role);
    return Results.Ok(new LoginResponse(token, "Bearer", 3600, role));
});

app.MapGet("/profile", (HttpRequest request, InsecureTokenValidator validator) =>
{
    if (!TryGetBearerToken(request, out var token))
    {
        return Results.Unauthorized();
    }

    if (!validator.TryValidate(token, out var userInfo, out var reason))
    {
        return Results.Json(new { error = "Token rechazado por formato", detail = reason }, statusCode: StatusCodes.Status401Unauthorized);
    }

    return Results.Ok(userInfo);
});

app.MapGet("/admin", (HttpRequest request, InsecureTokenValidator validator) =>
{
    if (!TryGetBearerToken(request, out var token))
    {
        return Results.Unauthorized();
    }

    if (!validator.TryValidate(token, out var userInfo, out var reason))
    {
        return Results.Json(new { error = "Token rechazado por formato", detail = reason }, statusCode: StatusCodes.Status401Unauthorized);
    }

    if (!string.Equals(userInfo!.Role, "admin", StringComparison.OrdinalIgnoreCase))
    {
        return Results.Json(new
        {
            error = "Acceso denegado",
            detail = "El token es valido para la API vulnerable, pero el claim role no es admin."
        }, statusCode: StatusCodes.Status403Forbidden);
    }

    return Results.Ok(new
    {
        message = "Acceso administrativo concedido por la API vulnerable",
        warning = "Este resultado es inseguro: el rol se ha confiado desde el payload sin validar la firma.",
        user = userInfo
    });
});

app.Run();

static bool TryGetBearerToken(HttpRequest request, out string token)
{
    token = string.Empty;
    var authorization = request.Headers.Authorization.ToString();

    if (string.IsNullOrWhiteSpace(authorization) ||
        !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
    {
        return false;
    }

    token = authorization["Bearer ".Length..].Trim();
    return token.Length > 0;
}

public partial class Program;
