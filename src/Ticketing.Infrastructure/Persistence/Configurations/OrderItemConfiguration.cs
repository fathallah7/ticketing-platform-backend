using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
  public void Configure(EntityTypeBuilder<OrderItem> builder)
  {
    builder.Property(i => i.Id).ValueGeneratedNever();
    builder.Property(i => i.UnitPrice).HasPrecision(10, 2);

    builder.HasIndex(i => new { i.OrderId, i.TicketTypeId }).IsUnique();
    builder.ToTable(t => t.HasCheckConstraint(
        "CK_OrderItems_Quantity", """ "Quantity" > 0 """));

    builder.HasOne(i => i.TicketType).WithMany()
        .HasForeignKey(i => i.TicketTypeId).OnDelete(DeleteBehavior.Restrict);
    builder.HasMany(i => i.Tickets).WithOne()
        .HasForeignKey(t => t.OrderItemId).OnDelete(DeleteBehavior.Restrict);
  }
}
