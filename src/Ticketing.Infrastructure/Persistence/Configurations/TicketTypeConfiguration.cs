using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Persistence.Configurations;

public class TicketTypeConfiguration : IEntityTypeConfiguration<TicketType>
{
  public void Configure(EntityTypeBuilder<TicketType> builder)
  {
    builder.Property(t => t.Id).ValueGeneratedNever();
    builder.Property(t => t.Name).HasMaxLength(100);
    builder.Property(t => t.Price).HasPrecision(10, 2);

    builder.ToTable(t =>
    {
      t.HasCheckConstraint("CK_TicketTypes_Available",
              """ "Available" >= 0 AND "Available" <= "Capacity" """);
      t.HasCheckConstraint("CK_TicketTypes_Price", """ "Price" >= 0 """);
      t.HasCheckConstraint("CK_TicketTypes_MaxPerOrder", """ "MaxPerOrder" > 0 """);
    });
  }
}
