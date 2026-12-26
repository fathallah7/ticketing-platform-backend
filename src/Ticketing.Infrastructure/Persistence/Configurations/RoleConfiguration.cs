using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Application.Auth;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
{
  public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
  {
    builder.HasData(new IdentityRole<Guid>
    {
      Id = Guid.Parse("019401a0-0000-7000-8000-000000000001"),
      Name = Roles.Organizer,
      NormalizedName = Roles.Organizer.ToUpperInvariant(),
      ConcurrencyStamp = "organizer-role"
    });
  }
}
