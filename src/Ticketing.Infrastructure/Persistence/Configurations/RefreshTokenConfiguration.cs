using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
  public void Configure(EntityTypeBuilder<RefreshToken> builder)
  {
    builder.Property(t => t.Id).ValueGeneratedNever();
    builder.Property(t => t.TokenHash).HasMaxLength(64);
    builder.HasIndex(t => t.TokenHash).IsUnique();

    builder.HasOne<ApplicationUser>().WithMany()
        .HasForeignKey(t => t.UserId)
        .OnDelete(DeleteBehavior.Cascade);
  }
}
