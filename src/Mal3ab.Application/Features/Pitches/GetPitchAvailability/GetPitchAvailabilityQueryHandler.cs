using Mal3ab.Application.Common;
using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Pitches.GetPitchAvailability;

public class GetPitchAvailabilityQueryHandler(
    IApplicationDbContext db,
    TimeProvider timeProvider)
    : IRequestHandler<GetPitchAvailabilityQuery, PitchAvailabilityResponse>
{
    public async Task<PitchAvailabilityResponse> Handle(
        GetPitchAvailabilityQuery request, CancellationToken cancellationToken)
    {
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

   
        var hours = (int)(venue.ClosesAt - venue.OpensAt).TotalHours;
        var firstLocalStart = request.Date.ToDateTime(venue.OpensAt);

        var candidates = new List<(DateTime StartUtc, DateTime EndUtc, TimeOnly Start, TimeOnly End, decimal Price)>();

        for (var i = 0; i < hours; i++)
        {
            var localStart = firstLocalStart.AddHours(i);
            var localEnd = localStart.AddHours(1);
            var startTime = TimeOnly.FromDateTime(localStart);

            var rule = pitch.PricingRules.FirstOrDefault(r =>
                r.DayOfWeek == localStart.DayOfWeek
                && startTime >= r.StartTime
                && startTime < r.EndTime);

  
            if (rule is null)
                continue;

            var startUtc = CairoTime.ToUtc(DateOnly.FromDateTime(localStart), startTime);

            candidates.Add((
                startUtc,
                startUtc.AddHours(1),
                startTime,
                TimeOnly.FromDateTime(localEnd),
                rule.PricePerHour));
        }

        if (candidates.Count == 0)
            return new PitchAvailabilityResponse(pitch.Id, request.Date, []);


        var now = timeProvider.GetUtcNow().UtcDateTime;
        var windowStart = candidates.Min(c => c.StartUtc);
        var windowEnd = candidates.Max(c => c.EndUtc);

        var taken = await db.Bookings
            .AsNoTracking()
            .Where(b => b.PitchId == pitch.Id
                        && b.StartUtc < windowEnd
                        && b.EndUtc > windowStart
                        && (b.Status == BookingStatus.Confirmed
                            || (b.Status == BookingStatus.Pending && b.HoldExpiresAtUtc > now)))
            .Select(b => new { b.StartUtc, b.EndUtc })
            .ToListAsync(cancellationToken);

       
        var slots = candidates
            .Select(c => new SlotResponse(
                c.Start,
                c.End,
                c.Price,
                IsAvailable: c.StartUtc > now
                             && !taken.Any(b => b.StartUtc < c.EndUtc && b.EndUtc > c.StartUtc)))
            .ToList();

        return new PitchAvailabilityResponse(pitch.Id, request.Date, slots);
    }
}
