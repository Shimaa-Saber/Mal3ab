using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Venues.GetVenueDetails;

public class GetVenueDetailsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetVenueDetailsQuery, VenueDetailsResponse>
{
    public async Task<VenueDetailsResponse> Handle(
        GetVenueDetailsQuery request, CancellationToken cancellationToken)
    {
        var venue = await db.Venues
            .AsNoTracking()
            .Where(v => v.Id == request.VenueId && v.Status == VenueStatus.Approved)
            .Select(v => new VenueDetailsResponse(
                v.Id,
                v.Name,
                v.Description,
                v.City,
                v.Area,
                v.Address,
                v.Latitude,
                v.Longitude,
                v.OpensAt,
                v.ClosesAt,
                db.Reviews.Where(r => r.VenueId == v.Id).Average(r => (double?)r.Rating),
                db.Reviews.Count(r => r.VenueId == v.Id),
                v.Amenities.Select(a => a.Amenity!.Name).ToList(),
                v.Pitches
                    .Where(p => p.IsActive)
                    .Select(p => new PitchSummary(
                        p.Id,
                        p.Name,
                        p.Format,
                        p.Surface,
                        p.PricingRules.Min(r => (decimal?)r.PricePerHour)))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Venue not found.");

        return venue;
    }
}
