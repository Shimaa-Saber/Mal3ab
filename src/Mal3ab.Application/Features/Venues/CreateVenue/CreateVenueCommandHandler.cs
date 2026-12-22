using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Entities;
using MediatR;

namespace Mal3ab.Application.Features.Venues.CreateVenue;

public class CreateVenueCommandHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser) : IRequestHandler<CreateVenueCommand, Guid>
{
    public async Task<Guid> Handle(CreateVenueCommand request, CancellationToken cancellationToken)
    {
        var venue = Venue.Create(
            currentUser.UserId,
            request.Name,
            request.Description,
            request.City,
            request.Area,
            request.Address,
            request.Latitude,
            request.Longitude,
            request.OpensAt,
            request.ClosesAt);

        db.Venues.Add(venue);
        await db.SaveChangesAsync(cancellationToken);

        return venue.Id;
    }
}
