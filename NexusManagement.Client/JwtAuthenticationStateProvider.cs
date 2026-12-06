using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace NexusManagement.Client.Services;

public sealed class JwtAuthenticationStateProvider(TokenStore tokenStore)
    : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous =
        new(new ClaimsIdentity());

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await tokenStore.GetAsync();

        if (string.IsNullOrWhiteSpace(token))
            return new AuthenticationState(Anonymous);

        try
        {
            var claims = ReadClaims(token);

            var exp = claims.FirstOrDefault(c => c.Type == "exp")?.Value;

            if (long.TryParse(exp, out var seconds) &&
                DateTimeOffset.FromUnixTimeSeconds(seconds) <= DateTimeOffset.UtcNow)
            {
                return new AuthenticationState(Anonymous);
            }

            var identityClaims = claims
                .Where(c => c.Type != "exp" &&
                            c.Type != "nbf" &&
                            c.Type != "iat")
                .Select(c => new Claim(MapClaimType(c.Type), c.Value));

            var identity = new ClaimsIdentity(
                identityClaims,
                "jwt",
                ClaimTypes.Name,
                ClaimTypes.Role);

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch
        {
            return new AuthenticationState(Anonymous);
        }
    }

    public void NotifyUserAuthenticationChanged() =>
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private static IEnumerable<Claim> ReadClaims(string token)
    {
        var parts = token.Split('.');

        if (parts.Length != 3)
            throw new FormatException("Invalid JWT.");

        var payload = parts[1]
            .Replace('-', '+')
            .Replace('_', '/');

        payload = payload.PadRight(
            payload.Length + (4 - payload.Length % 4) % 4,
            '=');

        using var document = JsonDocument.Parse(
            Encoding.UTF8.GetString(Convert.FromBase64String(payload)));

        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in property.Value.EnumerateArray())
                    yield return new Claim(property.Name, item.ToString());
            }
            else if (property.Value.ValueKind is
                     JsonValueKind.String or
                     JsonValueKind.Number or
                     JsonValueKind.True or
                     JsonValueKind.False)
            {
                yield return new Claim(property.Name, property.Value.ToString());
            }
        }
    }

    private static string MapClaimType(string type) => type switch
    {
        "unique_name" => ClaimTypes.Name,
        "nameid" => ClaimTypes.NameIdentifier,
        "role" or "roles" => ClaimTypes.Role,
        "email" => ClaimTypes.Email,
        _ => type
    };
}