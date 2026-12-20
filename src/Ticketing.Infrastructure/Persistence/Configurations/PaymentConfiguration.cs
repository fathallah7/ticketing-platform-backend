using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Identity;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
  public void Configure(EntityTypeBuilder<Payment> builder)
  {
    builder.Property(p => p.Id).ValueGeneratedNever();
    builder.Property(p => p.Amount).HasPrecision(10, 2);
    builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
    builder.Property(p => p.ProviderTransactionId).HasMaxLength(100);

    builder.HasIndex(p => p.ProviderTransactionId).IsUnique();

    builder.HasOne<Order>().WithMany()
        .HasForeignKey(p => p.OrderId).OnDelete(DeleteBehavior.Restrict);
  }
}
