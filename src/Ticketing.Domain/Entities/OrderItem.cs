namespace Ticketing.Domain.Entities;

public class OrderItem
{
  private readonly List<Ticket> _tickets = [];

  public Guid Id { get; private set; }
  public Guid OrderId { get; private set; }
  public Guid TicketTypeId { get; private set; }
  public TicketType TicketType { get; private set; } = null!;
  public int Quantity { get; private set; }
  public decimal UnitPrice { get; private set; }

  public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();

  private OrderItem() { }

  internal OrderItem(Guid orderId, Guid ticketTypeId, int quantity, decimal unitPrice)
  {
    Id = Guid.CreateVersion7();
    OrderId = orderId;
    TicketTypeId = ticketTypeId;
    Quantity = quantity;
    UnitPrice = unitPrice;
  }

  internal void GenerateTickets(Guid eventId)
  {
    for (var i = 0; i < Quantity; i++)
      _tickets.Add(new Ticket(Id, eventId));
  }
}
