using Ticketing.Domain.Enums;
using Ticketing.Domain.Exceptions;

namespace Ticketing.Domain.Entities;

public class Payment
{
  public Guid Id { get; private set; }
  public Guid OrderId { get; private set; }
  public decimal Amount { get; private set; }
  public PaymentStatus Status { get; private set; }
  public string? ProviderTransactionId { get; private set; }
  public DateTime CreatedAt { get; private set; }

  private Payment() { }

  public Payment(Guid orderId, decimal amount)
  {
    if (amount <= 0)
      throw new DomainException("Payment amount must be greater than zero.");

    Id = Guid.CreateVersion7();
    OrderId = orderId;
    Amount = amount;
    Status = PaymentStatus.Pending;
    CreatedAt = DateTime.UtcNow;
  }

  public void MarkAsSucceeded(string transactionId) =>
      Complete(PaymentStatus.Succeeded, transactionId);

  public void MarkAsFailed(string? transactionId) =>
      Complete(PaymentStatus.Failed, transactionId);

  public void MarkAsRefunded()
  {
    if (Status != PaymentStatus.Succeeded)
      throw new DomainException("Only successful payments can be refunded.");

    Status = PaymentStatus.Refunded;
  }

  private void Complete(PaymentStatus status, string? transactionId)
  {
    if (Status != PaymentStatus.Pending)
      throw new DomainException("This payment is already completed.");

    Status = status;
    ProviderTransactionId = transactionId;
  }
}
