using FluentValidation;

namespace Mal3ab.Application.Features.Bookings.CreateBooking;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.PitchId).NotEmpty();
        RuleFor(x => x.Date).NotEqual(default(DateOnly));
        RuleFor(x => x.Hours).InclusiveBetween(1, 3);
        RuleFor(x => x.StartTime)
            .Must(t => t.Minute == 0 && t.Second == 0)
            .WithMessage("Start time must be on the hour, for example 20:00.");
    }
}
