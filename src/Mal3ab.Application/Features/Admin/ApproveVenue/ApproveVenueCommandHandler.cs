using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Admin.ApproveVenue;

public class ApproveVenueCommandHandler(IApplicationDbContext db)
    : IRequestHandler<ApproveVenueCommand>
{
    public async Task Handle(ApproveVenueCommand request, CancellationToken cancellationToken)
    {
        var venue = await db.Venues
            .FirstOrDefaultAsync(v => v.Id == request.VenueId, cancellationToken)
            ?? throw new NotFoundException("Venue not found.");

        venue.Approve();

        await db.SaveChangesAsync(cancellationToken);
    }
}
