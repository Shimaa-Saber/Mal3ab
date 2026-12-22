using MediatR;

namespace Mal3ab.Application.Features.Pitches.AddPricingRule;

public record AddPricingRuleCommand(
    Guid PitchId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerHour) : IRequest<Guid>;
