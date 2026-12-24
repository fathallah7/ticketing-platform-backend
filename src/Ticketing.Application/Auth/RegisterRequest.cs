namespace Ticketing.Application.Auth;

public record RegisterRequest(
  string FullName,
  string Email,
  string Password,
  bool IsOrganizer
  );
