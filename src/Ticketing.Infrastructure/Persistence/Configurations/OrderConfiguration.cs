using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
  public void Configure(EntityTypeBuilder<Order> builder)
  {
    builder.Property(o => o.Id).ValueGeneratedNever();
    builder.Property(o => o.OrderNumber).HasMaxLength(30);
    builder.Property(o => o.BuyerName).HasMaxLength(150);
    builder.Property(o => o.BuyerEmail).HasMaxLength(256);
    builder.Property(o => o.BuyerPhone).HasMaxLength(20);
    builder.Property(o => o.TotalAmount).HasPrecision(10, 2);
    builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

    builder.HasIndex(o => o.OrderNumber).IsUnique();
    builder.HasIndex(o => new { o.Status, o.ReservedUntil });

    builder.HasOne<Event>().WithMany()
        .HasForeignKey(o => o.EventId).OnDelete(DeleteBehavior.Restrict);
    builder.HasOne<ApplicationUser>().WithMany()
        .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
    builder.HasMany(o => o.Items).WithOne()
        .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Restrict);
  }
}
