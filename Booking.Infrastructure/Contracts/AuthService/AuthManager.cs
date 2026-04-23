using Booking.Application.Abstractions;
using Booking.Domain.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Booking.Infrastructure.Contracts.AuthService;

public class AuthManager : IAuthManager
{
    private readonly IConfiguration _configuration;

    public AuthManager(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public string GenerateToken(User user)
    {
        var signingCredentials = GetSigningCredentials();

        var claims = GetClaims(user);

        var tokenOption = GenerateTokenOptions(signingCredentials, claims);

        return new JwtSecurityTokenHandler().WriteToken(tokenOption);
    }

    private JwtSecurityToken GenerateTokenOptions
    (SigningCredentials signingCredentials, List<Claim> claims)
    {
        var jwtSettings = _configuration.GetSection("JwtConfig");

        var expiration = DateTime.UtcNow.AddSeconds(
            Convert.ToDouble(jwtSettings
            .GetSection("lifetime").Value));

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiration,
            signingCredentials: signingCredentials);

        return token;
    }

    private SigningCredentials GetSigningCredentials()
    {
        var key = _configuration["JwtConfig:SecretKey"];

        var secret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));

        return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
    }

    private static List<Claim> GetClaims(User user)
    {
        var userRoles = user.UserRoles
            .Select(ur => ur.Role)
            .ToList();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Email),
            new(JwtRegisteredClaimNames.Jti, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
        };

        claims.AddRange(userRoles
            .Select(role => new Claim(ClaimTypes.Role, role.Name)));

        return claims;
    }

}