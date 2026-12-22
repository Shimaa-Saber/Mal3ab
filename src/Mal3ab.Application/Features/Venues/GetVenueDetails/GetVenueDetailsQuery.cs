using MediatR;

namespace Mal3ab.Application.Features.Venues.GetVenueDetails;

public record GetVenueDetailsQuery(Guid VenueId) : IRequest<VenueDetailsResponse>;
