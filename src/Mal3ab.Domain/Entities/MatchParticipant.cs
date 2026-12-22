using Mal3ab.Domain.Enums;

namespace Mal3ab.Domain.Entities;

/// <summary>Join entity between OpenMatch and User. Composite key (OpenMatchId, UserId).</summary>
public class MatchParticipant
{
    // Required by EF Core.
    private MatchParticipant() { }

    // Only the OpenMatch aggregate can create it.
    internal MatchParticipant(Guid openMatchId, Guid userId, ParticipantStatus status, DateTime utcNow)
    {
        OpenMatchId = openMatchId;
        UserId = userId;
        Status = status;
        JoinedAtUtc = utcNow;
    }

    public Guid OpenMatchId { get; private set; }

    public Guid UserId { get; private set; }

    public ParticipantStatus Status { get; private set; }

    public DateTime JoinedAtUtc { get; private set; }

    internal void Promote() => Status = ParticipantStatus.Joined;
}
