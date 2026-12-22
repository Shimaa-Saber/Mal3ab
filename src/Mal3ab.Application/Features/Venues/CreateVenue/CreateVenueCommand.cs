using MediatR;

namespace Mal3ab.Application.Features.Venues.CreateVenue;

public record CreateVenueCommand(
    string Name,
    string? Description,
    string City,
    string Area,
    string Address,
    double Latitude,
    double Longitude,
    TimeOnly OpensAt,
    TimeOnly ClosesAt) : IRequest<Guid>;
