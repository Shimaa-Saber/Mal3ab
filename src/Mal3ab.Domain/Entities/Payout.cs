using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>Settlement paid to a venue owner for a period, after the platform commission.</summary>
public class Payout : BaseEntity
{
    // Required by EF Core.
    private Payout() { }

    public Guid VenueId { get; private set; }

    public DateOnly PeriodStart { get; private set; }

    public DateOnly PeriodEnd { get; private set; }

    public decimal GrossAmount { get; private set; }

    public decimal CommissionAmount { get; private set; }

    public decimal NetAmount { get; private set; }

    public PayoutStatus Status { get; private set; }

    /// <param name="commissionRate">A fraction, for example 0.10 for 10%.</param>
    public static Payout Create(
        Guid venueId,
        DateOnly periodStart,
        DateOnly periodEnd,
        decimal grossAmount,
        decimal commissionRate)
    {
        if (periodEnd < periodStart)
            throw new DomainException("Period end cannot be before period start.");

        if (grossAmount < 0)
            throw new DomainException("Gross amount cannot be negative.");

        if (commissionRate is < 0 or > 1)
            throw new DomainException("Commission rate must be between 0 and 1.");

        var commission = Math.Round(grossAmount * commissionRate, 2);

        return new Payout
        {
            VenueId = venueId,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            GrossAmount = grossAmount,
            CommissionAmount = commission,
            NetAmount = grossAmount - commission,
            Status = PayoutStatus.Pending
        };
    }

    public void MarkPaid()
    {
        if (Status == PayoutStatus.Paid)
            throw new DomainException("This payout is already paid.");

        Status = PayoutStatus.Paid;
    }
}
