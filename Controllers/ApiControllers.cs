using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/auth/token")]
public class AuthTokenController : ControllerBase
{
    private readonly IConfiguration _configuration;
    public AuthTokenController(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    [HttpPost]
    public IActionResult Post([FromBody] AuthTokenRequest request)
    {
        if (request.Username == "admin" && request.Password == "password")
        {
            var secret = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not set.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var jwt = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: new[] { new Claim(ClaimTypes.Name, request.Username) },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );
            return Ok(new AuthTokenResponse(new JwtSecurityTokenHandler().WriteToken(jwt)));
        }
        return Unauthorized();
    }
    public record AuthTokenResponse(string Token);
}

[ApiController]
[Route("api/movies")]
[Authorize]
public class ApiMoviesController : ControllerBase
{
        private readonly MvcMovieContext _context;
        public ApiMoviesController(MvcMovieContext context)
        {
            _context = context;
        }
        // GET /api/movies
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Movie.ToList());
        }
}
// request a JWT token for the given username and password.
    public class AuthTokenRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
