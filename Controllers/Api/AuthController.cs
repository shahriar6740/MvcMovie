using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MvcMovie.Controllers.Api;

public record LoginRequest(string Username, string Password);
public record TokenResponse(string Token);

/// <summary>
/// POST /api/auth/token  { "username": "demo", "password": "Pa$$w0rd!" }  ->  { "token": "..." }
/// The token is signed with Jwt:Key and is valid for 30 minutes.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration config) : ControllerBase
{
    // Demo user for the lab (hard-coded on purpose; a real app would check a user store
    // with hashed passwords, e.g. ASP.NET Core Identity).
    private const string DemoUsername = "demo";
    private const string DemoPassword = "Pa$$w0rd!";

    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);

    [HttpPost("token")]
    public ActionResult<TokenResponse> CreateToken(LoginRequest request)
    {
        if (!IsValidLogin(request.Username, request.Password))
        {
            return Unauthorized();
        }

        // Same key, issuer and audience as the validation in Program.cs.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, request.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            Expires = DateTime.UtcNow.Add(TokenLifetime),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenResponse(token);
    }

    // Constant-time comparison, so response timing doesn't reveal how much of the input matched.
    private static bool IsValidLogin(string? username, string? password) =>
        FixedTimeEquals(username, DemoUsername) & FixedTimeEquals(password, DemoPassword);

    private static bool FixedTimeEquals(string? a, string b) =>
        a is not null &&
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
