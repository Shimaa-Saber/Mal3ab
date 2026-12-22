using Mal3ab.Domain.Common;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// Outbox pattern: an event is saved in the same transaction as the data change,
/// and a background job publishes it later. Nothing is lost if the app crashes in between.
/// </summary>
public class OutboxMessage : BaseEntity
{
    // Required by EF Core.
    private OutboxMessage() { }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime? ProcessedAtUtc { get; private set; }

    public static OutboxMessage Create(string type, string payload, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new DomainException("Message type is required.");

        return new OutboxMessage
        {
            Type = type.Trim(),
            Payload = payload ?? string.Empty,
            OccurredAtUtc = utcNow
        };
    }

    public void MarkProcessed(DateTime utcNow) => ProcessedAtUtc = utcNow;
}
