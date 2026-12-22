using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// One money movement. Payments are never edited to change the amount.
/// A refund is a new row with Type = Refund.
/// </summary>
public class Payment : BaseEntity
{
    // Required by EF Core.
    private Payment() { }

    public Guid BookingId { get; private set; }

    public string Provider { get; private set; } = string.Empty;

    /// <summary>The provider's own id for this transaction. Unique.</summary>
    public string ProviderReference { get; private set; } = string.Empty;

    public PaymentType Type { get; private set; }

    public decimal Amount { get; private set; }

    public PaymentStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Payment Create(
        Guid bookingId,
        string provider,
        string providerReference,
        PaymentType type,
        decimal amount,
        DateTime utcNow)
    {
        if (bookingId == Guid.Empty)
            throw new DomainException("Booking is required.");

        if (string.IsNullOrWhiteSpace(provider) || string.IsNullOrWhiteSpace(providerReference))
            throw new DomainException("Provider and provider reference are required.");

        if (amount <= 0)
            throw new DomainException("Amount must be greater than zero.");

        return new Payment
        {
            BookingId = bookingId,
            Provider = provider.Trim(),
            ProviderReference = providerReference.Trim(),
            Type = type,
            Amount = amount,
            Status = PaymentStatus.Pending,
            CreatedAtUtc = utcNow
        };
    }

    public void MarkSucceeded()
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Cannot mark a {Status} payment as succeeded.");

        Status = PaymentStatus.Succeeded;
    }

    public void MarkFailed()
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Cannot mark a {Status} payment as failed.");

        Status = PaymentStatus.Failed;
    }
}
