using FluentValidation;

namespace Mal3ab.Application.Features.Pitches.GetPitchAvailability;

public class GetPitchAvailabilityQueryValidator : AbstractValidator<GetPitchAvailabilityQuery>
{
    public GetPitchAvailabilityQueryValidator()
    {
        RuleFor(x => x.PitchId).NotEmpty();
        RuleFor(x => x.Date).NotEqual(default(DateOnly))
            .WithMessage("A valid date is required.");
    }
}
