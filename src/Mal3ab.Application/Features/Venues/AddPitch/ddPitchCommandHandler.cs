using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Venues.AddPitch;

public class AddPitchCommandHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser) : IRequestHandler<AddPitchCommand, Guid>
{
    public async Task<Guid> Handle(AddPitchCommand request, CancellationToken cancellationToken)
    {
        var venue = await db.Venues
            .Include(v => v.Pitches)
            .FirstOrDefaultAsync(v => v.Id == request.VenueId, cancellationToken)
            ?? throw new NotFoundException("Venue not found.");

        if (venue.OwnerId != currentUser.UserId)
            throw new ForbiddenException("You do not own this venue.");

        var pitch = venue.AddPitch(request.Name, request.Format, request.Surface);

        db.Pitches.Add(pitch);
        await db.SaveChangesAsync(cancellationToken);

        return pitch.Id;
    }
}
