using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NexusManagement.Application.DTOs;
using NexusManagement.Application.Interfaces;
using NexusManagement.Domain.Entities;

namespace NexusManagement.Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> users,
    IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new InvalidOperationException(
                "All registration fields are required.");
        }

        var email = request.Email.Trim();

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim()
        };

        var result = await users.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        var roleResult = await users.AddToRoleAsync(user, "Customer");

        if (!roleResult.Succeeded)
        {
            await users.DeleteAsync(user);

            throw new InvalidOperationException(
                string.Join("; ", roleResult.Errors.Select(x => x.Description)));
        }

        return await CreateTokenAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim();

        var user = await users.FindByEmailAsync(email);

        if (user is null ||
            !await users.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return await CreateTokenAsync(user);
    }

    private async Task<AuthResponse> CreateTokenAsync(AppUser user)
    {
        var roles = (await users.GetRolesAsync(user)).ToArray();

        var jwt = configuration.GetSection("Jwt");

        var keyValue = jwt["Key"]
            ?? throw new InvalidOperationException("JWT Key is missing.");

        var issuer = jwt["Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer is missing.");

        var audience = jwt["Audience"]
            ?? throw new InvalidOperationException("JWT Audience is missing.");

        var expiresMinutes = double.TryParse(
            jwt["ExpiresMinutes"],
            out var minutes)
                ? minutes
                : 60;

        var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty)
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keyValue));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new AuthResponse(
            tokenString,
            expires,
            user.FullName,
            user.Email ?? string.Empty,
            roles);
    }
}