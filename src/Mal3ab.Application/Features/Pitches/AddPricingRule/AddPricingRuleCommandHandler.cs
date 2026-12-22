using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Pitches.AddPricingRule;

public class AddPricingRuleCommandHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser) : IRequestHandler<AddPricingRuleCommand, Guid>
{
    public async Task<Guid> Handle(AddPricingRuleCommand request, CancellationToken cancellationToken)
    {
        var pitch = await db.Pitches
            .Include(p => p.PricingRules)
            .FirstOrDefaultAsync(p => p.Id == request.PitchId, cancellationToken)
            ?? throw new NotFoundException("Pitch not found.");

        var ownerId = await db.Venues
            .Where(v => v.Id == pitch.VenueId)
            .Select(v => v.OwnerId)
            .FirstAsync(cancellationToken);

        if (ownerId != currentUser.UserId)
            throw new ForbiddenException("You do not own this venue.");

        var rule = pitch.AddPricingRule(
            request.DayOfWeek,
            request.StartTime,
            request.EndTime,
            request.PricePerHour);

        db.PricingRules.Add(rule);
        await db.SaveChangesAsync(cancellationToken);

        return rule.Id;
    }
}
