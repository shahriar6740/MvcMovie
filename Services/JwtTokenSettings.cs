using Microsoft.IdentityModel.Tokens;

namespace MvcMovie.Services;

public sealed record JwtTokenSettings(
    string Issuer,
    string Audience,
    SymmetricSecurityKey SigningKey);
