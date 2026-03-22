using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HRManagement.API.Models.Domain;
using Microsoft.IdentityModel.Tokens;

namespace HRManagement.API.Services;

public interface ITokenService
{
    string GenerateToken(User user);
    DateTime GetExpiry();
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    private readonly SymmetricSecurityKey _key;
    private readonly int _expiryMinutes;

    public TokenService(IConfiguration config)
    {
        _config        = config;
        var jwtKey     = config["JwtSettings:Key"]
            ?? throw new InvalidOperationException("JWT Key not configured.");
        _key           = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        _expiryMinutes = int.Parse(config["JwtSettings:ExpiryMinutes"] ?? "480");
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name,           user.Username),
            new(ClaimTypes.Role,           user.RoleName),
            new("roleId",                  user.RoleId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var creds   = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var expiry  = GetExpiry();

        var token = new JwtSecurityToken(
            issuer:             _config["JwtSettings:Issuer"],
            audience:           _config["JwtSettings:Audience"],
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            expiry,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public DateTime GetExpiry() => DateTime.UtcNow.AddMinutes(_expiryMinutes);
}
