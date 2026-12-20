using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class EventStaffConfiguration : IEntityTypeConfiguration<EventStaff>
{
  public void Configure(EntityTypeBuilder<EventStaff> builder)
  {
    builder.HasKey(s => new { s.EventId, s.UserId });

    builder.HasOne<Event>().WithMany()
        .HasForeignKey(s => s.EventId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<ApplicationUser>().WithMany()
        .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
  }
}
