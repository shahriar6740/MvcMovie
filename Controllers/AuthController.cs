using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MvcMovie.Services;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private const string DemoUsername = "demo";
    private const string DemoPassword = "password";
    private readonly JwtTokenSettings _jwtSettings;

    public AuthController(JwtTokenSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }

    [HttpPost("token")]
    public IActionResult CreateToken([FromBody] TokenRequest request)
    {
        if (!string.Equals(request.Username, DemoUsername, StringComparison.Ordinal) ||
            !string.Equals(request.Password, DemoPassword, StringComparison.Ordinal))
        {
            return Unauthorized();
        }

        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: new[] { new Claim(ClaimTypes.Name, DemoUsername) },
            notBefore: now,
            expires: now.AddMinutes(30),
            signingCredentials: new SigningCredentials(
                _jwtSettings.SigningKey,
                SecurityAlgorithms.HmacSha256));

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}

public sealed class TokenRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
