using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TicketSystem.API.Interfaces;

namespace TicketSystem.API.Services;

public class AuthService(IConfiguration config) : IAuthService
{
    // Hardcoded admin credentials for the assignment demo
    private const string AdminUsername = "admin";
    private const string AdminPassword = "admin123";

    public string? Authenticate(string username, string password)
    {
        if (username != AdminUsername || password != AdminPassword)
            return null;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
