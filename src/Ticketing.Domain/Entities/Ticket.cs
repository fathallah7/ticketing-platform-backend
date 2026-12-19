using Ticketing.Domain.Enums;

namespace Ticketing.Domain.Entities;

public class Ticket
{
  public Guid Id { get; private set; }
  public Guid OrderItemId { get; private set; }
  public Guid EventId { get; private set; }
  public TicketStatus Status { get; private set; }
  public DateTime? UsedAt { get; private set; }
  public Guid? ScannedByUserId { get; private set; }

  private Ticket() { }

  internal Ticket(Guid orderItemId, Guid eventId)
  {
    Id = Guid.CreateVersion7();
    OrderItemId = orderItemId;
    EventId = eventId;
    Status = TicketStatus.Valid;
  }
}
