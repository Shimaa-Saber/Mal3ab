using Mal3ab.Domain.Common;

namespace Mal3ab.Domain.Entities;

public class PricingRule : BaseEntity
{
    // Required by EF Core.
    private PricingRule() { }

    // Only Pitch.AddPricingRule(...) can create a rule.
    internal PricingRule(Guid pitchId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, decimal pricePerHour)
    {
        PitchId = pitchId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        PricePerHour = pricePerHour;
    }

    public Guid PitchId { get; private set; }

    public DayOfWeek DayOfWeek { get; private set; }

    /// <summary>Local (Cairo) time.</summary>
    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public decimal PricePerHour { get; private set; }
}
