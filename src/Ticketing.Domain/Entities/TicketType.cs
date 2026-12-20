using Ticketing.Domain.Exceptions;

namespace Ticketing.Domain.Entities;

public class TicketType
{
  public Guid Id { get; private set; }
  public Guid EventId { get; private set; }
  public string Name { get; private set; } = null!;
  public decimal Price { get; private set; }
  public int Capacity { get; private set; }
  public int Available { get; private set; }
  public int MaxPerOrder { get; private set; }

  private TicketType() { }

  internal TicketType(Guid eventId, string name, decimal price, int capacity, int maxPerOrder)
  {
    if (string.IsNullOrWhiteSpace(name))
      throw new DomainException("Ticket type name is required.");
    if (price < 0)
      throw new DomainException("Price cannot be negative.");
    if (capacity <= 0)
      throw new DomainException("Capacity must be greater than zero.");
    if (maxPerOrder <= 0 || maxPerOrder > capacity)
      throw new DomainException("Max per order must be between 1 and the capacity.");

    Id = Guid.CreateVersion7();
    EventId = eventId;
    Name = name;
    Price = price;
    Capacity = capacity;
    Available = capacity;
    MaxPerOrder = maxPerOrder;
  }
}
