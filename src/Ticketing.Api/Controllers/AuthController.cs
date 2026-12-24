using Microsoft.AspNetCore.Mvc;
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
}
