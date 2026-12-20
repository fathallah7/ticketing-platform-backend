using Ticketing.Domain.Enums;
using Ticketing.Domain.Exceptions;

namespace Ticketing.Domain.Entities;

public class Order
{
  private readonly List<OrderItem> _items = [];

  public Guid Id { get; private set; }
  public string OrderNumber { get; private set; } = null!;
  public Guid EventId { get; private set; }
  public Guid? UserId { get; private set; }
  public string BuyerName { get; private set; } = null!;
  public string BuyerEmail { get; private set; } = null!;
  public string BuyerPhone { get; private set; } = null!;
  public decimal TotalAmount { get; private set; }
  public OrderStatus Status { get; private set; }
  public DateTime ReservedUntil { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime? PaidAt { get; private set; }
  public DateTime? TicketsEmailedAt { get; private set; }

  public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

  private Order() { }

  public Order(string orderNumber, Guid eventId, Guid? userId, string buyerName,
      string buyerEmail, string buyerPhone, DateTime reservedUntil)
  {
    if (string.IsNullOrWhiteSpace(buyerName))
      throw new DomainException("Buyer name is required.");
    if (string.IsNullOrWhiteSpace(buyerEmail))
      throw new DomainException("Buyer email is required.");

    Id = Guid.CreateVersion7();
    OrderNumber = orderNumber;
    EventId = eventId;
    UserId = userId;
    BuyerName = buyerName;
    BuyerEmail = buyerEmail;
    BuyerPhone = buyerPhone;
    Status = OrderStatus.Pending;
    ReservedUntil = reservedUntil;
    CreatedAt = DateTime.UtcNow;
  }

  public void AddItem(TicketType ticketType, int quantity)
  {
    if (Status != OrderStatus.Pending)
      throw new DomainException("Items can only be added to a pending order.");
    if (ticketType.EventId != EventId)
      throw new DomainException("Ticket type does not belong to this event.");
    if (quantity < 1 || quantity > ticketType.MaxPerOrder)
      throw new DomainException($"Quantity must be between 1 and {ticketType.MaxPerOrder}.");
    if (_items.Any(i => i.TicketTypeId == ticketType.Id))
      throw new DomainException("This ticket type is already in the order.");

    _items.Add(new OrderItem(Id, ticketType.Id, quantity, ticketType.Price));
    TotalAmount += ticketType.Price * quantity;
  }

  public void MarkAsPaid(DateTime utcNow)
  {
    if (Status is not (OrderStatus.Pending or OrderStatus.Expired))
      throw new DomainException("Only pending or expired orders can be paid.");
    if (_items.Count == 0)
      throw new DomainException("Cannot pay an order without items.");

    Status = OrderStatus.Paid;
    PaidAt = utcNow;

    foreach (var item in _items)
      item.GenerateTickets(EventId);
  }

  public void MarkAsExpired()
  {
    if (Status != OrderStatus.Pending)
      throw new DomainException("Only pending orders can expire.");

    Status = OrderStatus.Expired;
  }

  public void MarkTicketsEmailed(DateTime utcNow) => TicketsEmailedAt = utcNow;
}
