namespace Mal3ab.Api.Contracts;

public record AddPricingRuleRequest(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerHour);
