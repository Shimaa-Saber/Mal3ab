using System.Security.Cryptography;
using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// A reservation of one pitch for a time range. Behaves as a state machine:
/// Pending -> Confirmed -> Completed, or Pending -> Expired, or Pending/Confirmed -> Cancelled.
/// Time is always passed in (utcNow) so the rules can be unit tested.
/// </summary>
public class Booking : BaseEntity
{
    private static readonly TimeSpan MinDuration = TimeSpan.FromHours(1);
    private static readonly TimeSpan MaxDuration = TimeSpan.FromHours(3);

    // Required by EF Core. Use Booking.CreateHold(...) in code.
    private Booking() { }

    /// <summary>Short code the player shows at the venue, for example ML-7K2Q9X.</summary>
    public string Code { get; private set; } = string.Empty;

    public Guid PlayerId { get; private set; }

    public Guid PitchId { get; private set; }

    public DateTime StartUtc { get; private set; }

    public DateTime EndUtc { get; private set; }

    public BookingStatus Status { get; private set; }

    /// <summary>Snapshot of the price at booking time. Later price changes do not affect this booking.</summary>
    public decimal PricePerHour { get; private set; }

    public decimal ServiceFee { get; private set; }

    public decimal TotalAmount { get; private set; }

    public decimal DepositAmount { get; private set; }

    public DateTime HoldExpiresAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>Concurrency token (SQL Server rowversion). Configured in Infrastructure.</summary>
    public byte[] RowVersion { get; private set; } = [];

    public static Booking CreateHold(
        Guid playerId,
        Pitch pitch,
        DateTime startUtc,
        DateTime endUtc,
        decimal pricePerHour,
        decimal serviceFee,
        decimal depositAmount,
        DateTime utcNow,
        TimeSpan holdDuration)
    {
        if (playerId == Guid.Empty)
            throw new DomainException("Player is required.");

        if (!pitch.IsActive)
            throw new DomainException("This pitch is not available for booking.");

        if (startUtc <= utcNow)
            throw new DomainException("Booking must start in the future.");

        var duration = endUtc - startUtc;

        if (duration < MinDuration || duration > MaxDuration || duration.TotalMinutes % 60 != 0)
            throw new DomainException("Booking must be 1 to 3 whole hours.");

        if (pricePerHour <= 0)
            throw new DomainException("Price per hour must be greater than zero.");

        if (serviceFee < 0)
            throw new DomainException("Service fee cannot be negative.");

        var total = Math.Round(pricePerHour * (decimal)duration.TotalHours, 2) + serviceFee;

        if (depositAmount <= 0 || depositAmount > total)
            throw new DomainException("Deposit must be greater than zero and not more than the total.");

        return new Booking
        {
            Code = GenerateCode(),
            PlayerId = playerId,
            PitchId = pitch.Id,
            StartUtc = startUtc,
            EndUtc = endUtc,
            Status = BookingStatus.Pending,
            PricePerHour = pricePerHour,
            ServiceFee = serviceFee,
            TotalAmount = total,
            DepositAmount = depositAmount,
            HoldExpiresAtUtc = utcNow + holdDuration,
            CreatedAtUtc = utcNow
        };
    }

    /// <summary>Call when the payment provider confirms the deposit.</summary>
    public void ConfirmPayment(DateTime utcNow)
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException($"Cannot confirm a booking that is {Status}.");

        // A late payment cannot confirm the booking because the slot may already be taken.
        // The caller should refund it.
        if (utcNow > HoldExpiresAtUtc)
            throw new DomainException("The hold on this slot has expired.");

        Status = BookingStatus.Confirmed;
    }

    /// <summary>Called by the background job for holds that were never paid.</summary>
    public void Expire(DateTime utcNow)
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException($"Cannot expire a booking that is {Status}.");

        if (utcNow < HoldExpiresAtUtc)
            throw new DomainException("The hold has not expired yet.");

        Status = BookingStatus.Expired;
    }

    public void Cancel(DateTime utcNow)
    {
        if (Status is not (BookingStatus.Pending or BookingStatus.Confirmed))
            throw new DomainException($"Cannot cancel a booking that is {Status}.");

        if (utcNow >= StartUtc)
            throw new DomainException("Cannot cancel a booking that has already started.");

        Status = BookingStatus.Cancelled;
    }

    public void Complete(DateTime utcNow)
    {
        if (Status != BookingStatus.Confirmed)
            throw new DomainException($"Cannot complete a booking that is {Status}.");

        if (utcNow < EndUtc)
            throw new DomainException("The booking has not finished yet.");

        Status = BookingStatus.Completed;
    }

    /// <summary>
    /// Default cancellation policy: 100% refund 24+ hours before kick-off, 50% from 24 to 6 hours, nothing after that.
    /// </summary>
    public int GetRefundPercentage(DateTime utcNow)
    {
        var timeToStart = StartUtc - utcNow;

        if (timeToStart >= TimeSpan.FromHours(24)) return 100;
        if (timeToStart >= TimeSpan.FromHours(6)) return 50;
        return 0;
    }

    private static string GenerateCode()
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no I, O, 0, 1 to avoid confusion
        var chars = new char[6];

        for (var i = 0; i < chars.Length; i++)
            chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];

        return $"ML-{new string(chars)}";
    }
}
