using MediatR;

namespace Mal3ab.Application.Features.Bookings.GetBookingDetails;

public record GetBookingDetailsQuery(Guid BookingId) : IRequest<BookingDetailsResponse>;
