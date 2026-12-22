using MediatR;

namespace Mal3ab.Application.Features.Admin.ApproveVenue;

public record ApproveVenueCommand(Guid VenueId) : IRequest;
