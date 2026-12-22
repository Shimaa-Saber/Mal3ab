using FluentValidation;

namespace Mal3ab.Application.Features.Venues.AddPitch;

public class AddPitchCommandValidator : AbstractValidator<AddPitchCommand>
{
    public AddPitchCommandValidator()
    {
        RuleFor(x => x.VenueId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Format).IsInEnum();
        RuleFor(x => x.Surface).NotEmpty().MaximumLength(100);
    }
}
