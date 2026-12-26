namespace Ticketing.Application.Auth;

public interface IAuthService
{
  Task<Guid> RegisterAsync(RegisterRequest request);
  Task<AuthResponse> LoginAsync(LoginRequest request);
  Task<AuthResponse> RefreshAsync(RefreshRequest request);
  Task LogoutAsync(RefreshRequest request);
}
