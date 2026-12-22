using Mal3ab.Domain.Common;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// Every webhook from the payment provider is stored here first.
/// ExternalEventId has a unique index, so the same event delivered twice is processed once (idempotency).
/// </summary>
public class PaymentWebhookEvent : BaseEntity
{
    // Required by EF Core.
    private PaymentWebhookEvent() { }

    public string Provider { get; private set; } = string.Empty;

    public string ExternalEventId { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTime? ProcessedAtUtc { get; private set; }

    public static PaymentWebhookEvent Receive(string provider, string externalEventId, string payload)
    {
        if (string.IsNullOrWhiteSpace(provider) || string.IsNullOrWhiteSpace(externalEventId))
            throw new DomainException("Provider and external event id are required.");

        return new PaymentWebhookEvent
        {
            Provider = provider.Trim(),
            ExternalEventId = externalEventId.Trim(),
            Payload = payload ?? string.Empty
        };
    }

    public void MarkProcessed(DateTime utcNow)
    {
        if (ProcessedAtUtc is not null)
            throw new DomainException("This event was already processed.");

        ProcessedAtUtc = utcNow;
    }
}
