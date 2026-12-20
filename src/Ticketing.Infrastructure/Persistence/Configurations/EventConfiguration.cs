using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
  public void Configure(EntityTypeBuilder<Event> builder)
  {
    builder.Property(e => e.Id).ValueGeneratedNever();
    builder.Property(e => e.Title).HasMaxLength(200);
    builder.Property(e => e.VenueName).HasMaxLength(200);
    builder.Property(e => e.Address).HasMaxLength(500);
    builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

    builder.HasIndex(e => new { e.Status, e.StartsAt });
    builder.ToTable(t => t.HasCheckConstraint(
        "CK_Events_Dates", """ "EndsAt" > "StartsAt" """));

    builder.HasOne<ApplicationUser>().WithMany()
        .HasForeignKey(e => e.OrganizerId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.HasMany(e => e.TicketTypes).WithOne()
        .HasForeignKey(t => t.EventId)
        .OnDelete(DeleteBehavior.Restrict);
  }
}
