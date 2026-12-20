using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
  public void Configure(EntityTypeBuilder<Ticket> builder)
  {
    builder.Property(t => t.Id).ValueGeneratedNever();
    builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

    builder.HasOne<Event>().WithMany()
        .HasForeignKey(t => t.EventId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<ApplicationUser>().WithMany()
        .HasForeignKey(t => t.ScannedByUserId).OnDelete(DeleteBehavior.Restrict);
  }
}
