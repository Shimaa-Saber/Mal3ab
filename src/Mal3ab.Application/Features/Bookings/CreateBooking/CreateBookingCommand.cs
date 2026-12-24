using MediatR;

namespace Mal3ab.Application.Features.Bookings.CreateBooking;

public record CreateBookingCommand(
    Guid PitchId,
    DateOnly Date,
    TimeOnly StartTime,
    int Hours) : IRequest<Guid>;
