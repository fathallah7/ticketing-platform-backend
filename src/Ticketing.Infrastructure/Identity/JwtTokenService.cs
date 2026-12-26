using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Ticketing.Infrastructure.Identity;

public class JwtTokenService(IOptions<JwtSettings> options)
{
  private readonly JwtSettings _settings = options.Value;

  public (string Token, DateTime ExpiresAt) CreateAccessToken(ApplicationUser user, IList<string> roles)
  {
    var expiresAt = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

    var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
    claims.AddRange(roles.Select(role => new Claim("role", role)));

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

    var descriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = expiresAt,
      Issuer = _settings.Issuer,
      Audience = _settings.Audience,
      SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
    };

    var token = new JsonWebTokenHandler().CreateToken(descriptor);
    return (token, expiresAt);
  }

  public (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken()
  {
    var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    var expiresAt = DateTime.UtcNow.AddDays(_settings.RefreshTokenDays);
    return (token, HashToken(token), expiresAt);
  }

  public static string HashToken(string token) =>
      Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
