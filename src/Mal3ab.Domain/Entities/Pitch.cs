using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

public class Pitch : BaseEntity
{
    private readonly List<PricingRule> _pricingRules = [];

    // Required by EF Core.
    private Pitch() { }

    // Only Venue.AddPitch(...) can create a pitch.
    internal Pitch(Guid venueId, string name, PitchFormat format, string surface)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Pitch name is required.");

        if (!Enum.IsDefined(format))
            throw new DomainException("Invalid pitch format.");

        VenueId = venueId;
        Name = name.Trim();
        Format = format;
        Surface = string.IsNullOrWhiteSpace(surface) ? "Artificial turf" : surface.Trim();
        IsActive = true;
    }

    public Guid VenueId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public PitchFormat Format { get; private set; }

    public string Surface { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<PricingRule> PricingRules => _pricingRules.AsReadOnly();

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public PricingRule AddPricingRule(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, decimal pricePerHour)
    {
        // Rules cannot cross midnight. For late-night hours, add a rule on the next day.
        if (startTime >= endTime)
            throw new DomainException("Start time must be earlier than end time.");

        if (pricePerHour <= 0)
            throw new DomainException("Price per hour must be greater than zero.");

        var overlaps = _pricingRules.Any(r =>
            r.DayOfWeek == dayOfWeek && startTime < r.EndTime && r.StartTime < endTime);

        if (overlaps)
            throw new DomainException("This pricing rule overlaps an existing rule on the same day.");

        var rule = new PricingRule(Id, dayOfWeek, startTime, endTime, pricePerHour);
        _pricingRules.Add(rule);
        return rule;
    }

    /// <summary>
    /// Price per hour for a local (Cairo) day and time. Throws when no rule covers it.
    /// </summary>
    public decimal GetPricePerHour(DayOfWeek dayOfWeek, TimeOnly localTime)
    {
        var rule = _pricingRules.FirstOrDefault(r =>
            r.DayOfWeek == dayOfWeek && localTime >= r.StartTime && localTime < r.EndTime);

        return rule?.PricePerHour
            ?? throw new DomainException($"No price is defined for {dayOfWeek} at {localTime:HH:mm}.");
    }
}
