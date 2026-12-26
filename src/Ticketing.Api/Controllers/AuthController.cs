using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Ticketing.Api.Common;
using Ticketing.Application.Auth;

namespace Ticketing.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
  [HttpPost("register")]
  public async Task<IActionResult> Register(RegisterRequest request)
  {
    var userId = await authService.RegisterAsync(request);

    return StatusCode(StatusCodes.Status201Created,
        ApiResponse<Guid>.Ok(userId, "Account created. Please log in."));
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login(LoginRequest request)
  {
    var response = await authService.LoginAsync(request);
    return Ok(ApiResponse<AuthResponse>.Ok(response));
  }

  [Authorize]
  [HttpGet("me")]
  public IActionResult Me()
  {
    var me = new
    {
      Id = User.FindFirstValue("sub"),
      Email = User.FindFirstValue("email"),
      Roles = User.FindAll("role").Select(c => c.Value)
    };

    return Ok(ApiResponse<object>.Ok(me));
  }

  [HttpPost("refresh")]
  public async Task<IActionResult> Refresh(RefreshRequest request)
  {
    var response = await authService.RefreshAsync(request);
    return Ok(ApiResponse<AuthResponse>.Ok(response));
  }

  [HttpPost("logout")]
  public async Task<IActionResult> Logout(RefreshRequest request)
  {
    await authService.LogoutAsync(request);
    return NoContent();
  }
}
