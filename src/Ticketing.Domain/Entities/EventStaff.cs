namespace Ticketing.Domain.Entities;

public class EventStaff
{
  public Guid EventId { get; private set; }
  public Guid UserId { get; private set; }
  public DateTime AssignedAt { get; private set; }

  private EventStaff() { }

  public EventStaff(Guid eventId, Guid userId)
  {
    EventId = eventId;
    UserId = userId;
    AssignedAt = DateTime.UtcNow;
  }
}
