namespace Mal3ab.Application.Features.Pitches.GetPitchAvailability;

public record PitchAvailabilityResponse(
    Guid PitchId,
    DateOnly Date,
    IReadOnlyList<SlotResponse> Slots);

public record SlotResponse(
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal Price,
    bool IsAvailable);
