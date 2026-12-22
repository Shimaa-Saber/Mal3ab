using FluentValidation;

namespace Mal3ab.Application.Features.Pitches.AddPricingRule;

public class AddPricingRuleCommandValidator : AbstractValidator<AddPricingRuleCommand>
{
    public AddPricingRuleCommandValidator()
    {
        RuleFor(x => x.PitchId).NotEmpty();
        RuleFor(x => x.DayOfWeek).IsInEnum();
        RuleFor(x => x.PricePerHour).GreaterThan(0).LessThanOrEqualTo(100_000);
        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be later than start time.");
    }
}
