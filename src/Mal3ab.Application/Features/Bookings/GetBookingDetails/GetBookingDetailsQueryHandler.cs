using Mal3ab.Application.Common;
using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Bookings.GetBookingDetails;

public class GetBookingDetailsQueryHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<GetBookingDetailsQuery, BookingDetailsResponse>
{
    public async Task<BookingDetailsResponse> Handle(
        GetBookingDetailsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var row = await (
            from b in db.Bookings.AsNoTracking()
            join p in db.Pitches.AsNoTracking() on b.PitchId equals p.Id
            join v in db.Venues.AsNoTracking() on p.VenueId equals v.Id
            where b.Id == request.BookingId && b.PlayerId == userId
            select new
            {
                b.Id,
                b.Code,
                b.Status,
                VenueName = v.Name,
                v.Area,
                PitchName = p.Name,
                b.StartUtc,
                b.EndUtc,
                b.PricePerHour,
                b.ServiceFee,
                b.TotalAmount,
                b.DepositAmount,
                b.HoldExpiresAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Booking not found.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var localStart = CairoTime.ToLocal(row.StartUtc);
        var localEnd = CairoTime.ToLocal(row.EndUtc);

        var secondsLeft = row.Status == BookingStatus.Pending && row.HoldExpiresAtUtc > now
            ? (int)(row.HoldExpiresAtUtc - now).TotalSeconds
            : 0;

        var showCode = row.Status is BookingStatus.Confirmed or BookingStatus.Completed;

        return new BookingDetailsResponse(
            row.Id,
            showCode ? row.Code : null,
            row.Status,
            row.VenueName,
            row.Area,
            row.PitchName,
            DateOnly.FromDateTime(localStart),
            TimeOnly.FromDateTime(localStart),
            TimeOnly.FromDateTime(localEnd),
            row.PricePerHour,
            row.ServiceFee,
            row.TotalAmount,
            row.DepositAmount,
            secondsLeft);
    }
}
