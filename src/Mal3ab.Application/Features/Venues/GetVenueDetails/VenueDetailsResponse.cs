using Mal3ab.Domain.Enums;

namespace Mal3ab.Application.Features.Venues.GetVenueDetails;

public record VenueDetailsResponse(
    Guid Id,
    string Name,
    string? Description,
    string City,
    string Area,
    string Address,
    double Latitude,
    double Longitude,
    TimeOnly OpensAt,
    TimeOnly ClosesAt,
    double? AverageRating,
    int ReviewCount,
    IReadOnlyList<string> Amenities,
    IReadOnlyList<PitchSummary> Pitches);

public record PitchSummary(
    Guid Id,
    string Name,
    PitchFormat Format,
    string Surface,
    decimal? PricePerHourFrom);
