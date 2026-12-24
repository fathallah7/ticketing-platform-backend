using Microsoft.AspNetCore.Identity;
using Ticketing.Application.Auth;
using Ticketing.Application.Common.Exceptions;

namespace Ticketing.Infrastructure.Identity;

public class AuthService(UserManager<ApplicationUser> userManager) : IAuthService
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
