using MediatR;

namespace Mal3ab.Application.Features.Pitches.GetPitchAvailability;

public record GetPitchAvailabilityQuery(Guid PitchId, DateOnly Date)
    : IRequest<PitchAvailabilityResponse>;
