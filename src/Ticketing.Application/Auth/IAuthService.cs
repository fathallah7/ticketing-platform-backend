namespace Ticketing.Application.Auth;

public interface IAuthService
{
  Task<Guid> RegisterAsync(RegisterRequest request);
}
