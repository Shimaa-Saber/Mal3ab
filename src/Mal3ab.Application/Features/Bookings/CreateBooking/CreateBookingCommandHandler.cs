using Mal3ab.Application.Common;
using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Entities;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Bookings.CreateBooking;

public class CreateBookingCommandHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<CreateBookingCommand, Guid>
{
    public async Task<Guid> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var pitch = await db.Pitches
            .AsNoTracking()
            .Include(p => p.PricingRules)
            .FirstOrDefaultAsync(p => p.Id == request.PitchId && p.IsActive, cancellationToken)
            ?? throw new NotFoundException("Pitch not found.");

        var venue = await db.Venues
            .AsNoTracking()
            .Where(v => v.Id == pitch.VenueId && v.Status == VenueStatus.Approved)
            .Select(v => new { v.OpensAt, v.ClosesAt })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Pitch not found.");

        
        var opensCrossMidnight = venue.ClosesAt <= venue.OpensAt;
        var localStart = request.Date.ToDateTime(request.StartTime);
        if (opensCrossMidnight && request.StartTime < venue.OpensAt)
            localStart = localStart.AddDays(1);

        var sessionStart = request.Date.ToDateTime(venue.OpensAt);
        var sessionEnd = sessionStart + (venue.ClosesAt - venue.OpensAt);

        if (localStart < sessionStart || localStart.AddHours(request.Hours) > sessionEnd)
            throw new DomainException("The selected time is outside the venue's opening hours.");

        var prices = new List<decimal>();
        for (var i = 0; i < request.Hours; i++)
        {
            var hourStart = localStart.AddHours(i);
            var time = TimeOnly.FromDateTime(hourStart);

            var rule = pitch.PricingRules.FirstOrDefault(r =>
                r.DayOfWeek == hourStart.DayOfWeek
                && time >= r.StartTime
                && time < r.EndTime)
                ?? throw new DomainException("No price is defined for the selected time.");

            prices.Add(rule.PricePerHour);
        }

        if (prices.Distinct().Count() > 1)
            throw new DomainException(
                "The selected hours have different prices. Please book them separately.");

       
        var startUtc = CairoTime.ToUtc(
            DateOnly.FromDateTime(localStart), TimeOnly.FromDateTime(localStart));
        var endUtc = startUtc.AddHours(request.Hours);

      
        var isTaken = await db.Bookings.AnyAsync(b =>
            b.PitchId == pitch.Id
            && b.StartUtc < endUtc
            && b.EndUtc > startUtc
            && (b.Status == BookingStatus.Confirmed
                || (b.Status == BookingStatus.Pending && b.HoldExpiresAtUtc > now)),
            cancellationToken);

        if (isTaken)
            throw new ConflictException("This time slot is no longer available.");

       
        var booking = Booking.CreateHold(
            currentUser.UserId,
            pitch,
            startUtc,
            endUtc,
            prices[0],
            BookingPolicy.ServiceFee,
            BookingPolicy.DepositAmount,
            now,
            BookingPolicy.HoldDuration);

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);

        return booking.Id;
    }
}
