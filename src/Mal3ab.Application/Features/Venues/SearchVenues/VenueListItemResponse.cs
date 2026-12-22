using Mal3ab.Domain.Enums;

namespace Mal3ab.Application.Features.Venues.SearchVenues;

public record VenueListItemResponse(
    Guid Id,
    string Name,
    string City,
    string Area,
    double Latitude,
    double Longitude,
    double? AverageRating,
    int ReviewCount,
    decimal? PricePerHourFrom,
    IReadOnlyList<PitchFormat> Formats);
