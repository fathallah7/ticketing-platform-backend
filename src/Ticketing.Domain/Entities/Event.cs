using Ticketing.Domain.Enums;
using Ticketing.Domain.Exceptions;

namespace Ticketing.Domain.Entities;

public class Event
{
  private readonly List<TicketType> _ticketTypes = [];

  public Guid Id { get; private set; }
  public Guid OrganizerId { get; private set; }
  public string Title { get; private set; } = null!;
  public string Description { get; private set; } = null!;
  public string VenueName { get; private set; } = null!;
  public string Address { get; private set; } = null!;
  public DateTime StartsAt { get; private set; }
  public DateTime EndsAt { get; private set; }
  public EventStatus Status { get; private set; }
  public DateTime CreatedAt { get; private set; }

  public IReadOnlyCollection<TicketType> TicketTypes => _ticketTypes.AsReadOnly();

  private Event() { }

  public Event(Guid organizerId, string title, string description,
      string venueName, string address, DateTime startsAt, DateTime endsAt)
  {
    if (string.IsNullOrWhiteSpace(title))
      throw new DomainException("Event title is required.");
    if (endsAt <= startsAt)
      throw new DomainException("Event must end after it starts.");

    Id = Guid.CreateVersion7();
    OrganizerId = organizerId;
    Title = title;
    Description = description;
    VenueName = venueName;
    Address = address;
    StartsAt = startsAt;
    EndsAt = endsAt;
    Status = EventStatus.Draft;
    CreatedAt = DateTime.UtcNow;
  }

  public TicketType AddTicketType(string name, decimal price, int capacity, int maxPerOrder)
  {
    if (Status == EventStatus.Cancelled)
      throw new DomainException("Cannot add ticket types to a cancelled event.");

    var ticketType = new TicketType(Id, name, price, capacity, maxPerOrder);
    _ticketTypes.Add(ticketType);
    return ticketType;
  }

  public void Publish(DateTime utcNow)
  {
    if (Status != EventStatus.Draft)
      throw new DomainException("Only draft events can be published.");
    if (_ticketTypes.Count == 0)
      throw new DomainException("Add at least one ticket type before publishing.");
    if (StartsAt <= utcNow)
      throw new DomainException("Cannot publish an event that has already started.");

    Status = EventStatus.Published;
  }

  public void Cancel()
  {
    if (Status != EventStatus.Published)
      throw new DomainException("Only published events can be cancelled.");

    Status = EventStatus.Cancelled;
  }
}
