using Microsoft.AspNetCore.Identity;

namespace Ticketing.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
  public string FullName { get; set; } = null!;
}
