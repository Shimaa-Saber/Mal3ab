using Mal3ab.Domain.Enums;
using MediatR;

namespace Mal3ab.Application.Features.Venues.AddPitch;

public record AddPitchCommand(
    Guid VenueId,
    string Name,
    PitchFormat Format,
    string Surface) : IRequest<Guid>;
