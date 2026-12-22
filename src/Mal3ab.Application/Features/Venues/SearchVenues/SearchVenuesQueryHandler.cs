using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Application.Common.Models;
using Mal3ab.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Venues.SearchVenues;

public class SearchVenuesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<SearchVenuesQuery, PagedResult<VenueListItemResponse>>
{
    public async Task<PagedResult<VenueListItemResponse>> Handle(
        SearchVenuesQuery request, CancellationToken cancellationToken)
    {
      
        var query = db.Venues
            .AsNoTracking()
            .Where(v => v.Status == VenueStatus.Approved
                        && v.Pitches.Any(p => p.IsActive));

       
        if (!string.IsNullOrWhiteSpace(request.Area))
        {
            var area = request.Area.Trim();
            query = query.Where(v => v.Area.Contains(area));
        }

        var format = request.Format;
        var maxPrice = request.MaxPrice;

        if (format.HasValue || maxPrice.HasValue)
        {
            query = query.Where(v => v.Pitches.Any(p =>
                p.IsActive
                && (format == null || p.Format == format)
                && (maxPrice == null || p.PricingRules.Any(r => r.PricePerHour <= maxPrice))));
        }

       
        var totalCount = await query.CountAsync(cancellationToken);

    
        var items = await query
            .OrderBy(v => v.Name)
            .ThenBy(v => v.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(v => new VenueListItemResponse(
                v.Id,
                v.Name,
                v.City,
                v.Area,
                v.Latitude,
                v.Longitude,
                db.Reviews.Where(r => r.VenueId == v.Id).Average(r => (double?)r.Rating),
                db.Reviews.Count(r => r.VenueId == v.Id),
                v.Pitches
                    .Where(p => p.IsActive)
                    .SelectMany(p => p.PricingRules)
                    .Min(r => (decimal?)r.PricePerHour),
                v.Pitches
                    .Where(p => p.IsActive)
                    .Select(p => p.Format)
                    .Distinct()
                    .ToList()))
            .ToListAsync(cancellationToken);

        return new PagedResult<VenueListItemResponse>(
            items, request.Page, request.PageSize, totalCount);
    }
}
