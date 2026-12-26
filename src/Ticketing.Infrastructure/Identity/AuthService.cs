using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Auth;
using Ticketing.Application.Common.Exceptions;
using Ticketing.Infrastructure.Persistence;

namespace Ticketing.Infrastructure.Identity;

public class AuthService(
  UserManager<ApplicationUser> userManager,
  JwtTokenService jwtTokenService,
  AppDbContext db) : IAuthService
{
  public async Task<Guid> RegisterAsync(RegisterRequest request)
  {
    var user = new ApplicationUser
    {
      Id = Guid.CreateVersion7(),
      UserName = request.Email,
      Email = request.Email,
      FullName = request.FullName
    };

    var result = await userManager.CreateAsync(user, request.Password);
    ThrowIfFailed(result);

    if (request.IsOrganizer)
      ThrowIfFailed(await userManager.AddToRoleAsync(user, Roles.Organizer));

    return user.Id;
  }

  public async Task<AuthResponse> LoginAsync(LoginRequest request)
  {
    var user = await userManager.FindByEmailAsync(request.Email);

    if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
      throw new UnauthorizedException("Invalid email or password.");

    return await IssueTokensAsync(user);
  }

  public async Task<AuthResponse> RefreshAsync(RefreshRequest request)
  {
    var hash = JwtTokenService.HashToken(request.RefreshToken);
    var stored = await db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == hash)
        ?? throw new UnauthorizedException("Invalid refresh token.");

    var now = DateTime.UtcNow;

    if (stored.RevokedAt is not null)
    {
      await RevokeAllAsync(stored.UserId, now);
      throw new UnauthorizedException("Invalid refresh token.");
    }

    if (stored.ExpiresAt <= now)
      throw new UnauthorizedException("Refresh token has expired.");

    var user = await userManager.FindByIdAsync(stored.UserId.ToString())
        ?? throw new UnauthorizedException("Invalid refresh token.");

    stored.RevokedAt = now;
    return await IssueTokensAsync(user);
  }

  public async Task LogoutAsync(RefreshRequest request)
  {
    var hash = JwtTokenService.HashToken(request.RefreshToken);
    var stored = await db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == hash);

    if (stored is { RevokedAt: null })
    {
      stored.RevokedAt = DateTime.UtcNow;
      await db.SaveChangesAsync();
    }
  }

  private async Task<AuthResponse> IssueTokensAsync(ApplicationUser user)
  {
    var roles = await userManager.GetRolesAsync(user);
    var (accessToken, accessExpiresAt) = jwtTokenService.CreateAccessToken(user, roles);
    var (refreshToken, refreshHash, refreshExpiresAt) = jwtTokenService.CreateRefreshToken();

    db.RefreshTokens.Add(new RefreshToken
    {
      Id = Guid.CreateVersion7(),
      UserId = user.Id,
      TokenHash = refreshHash,
      CreatedAt = DateTime.UtcNow,
      ExpiresAt = refreshExpiresAt
    });
    await db.SaveChangesAsync();

    return new AuthResponse(accessToken, accessExpiresAt, refreshToken, refreshExpiresAt);
  }

  private Task RevokeAllAsync(Guid userId, DateTime now) =>
      db.RefreshTokens
          .Where(t => t.UserId == userId && t.RevokedAt == null)
          .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));

  private static void ThrowIfFailed(IdentityResult result)
  {
    if (result.Succeeded)
      return;

    if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
      throw new ConflictException("Email is already registered.");

    var errors = result.Errors
        .GroupBy(e => e.Code.StartsWith("Password") ? "password" : "email")
        .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

    throw new RequestValidationException(errors);
  }
}
