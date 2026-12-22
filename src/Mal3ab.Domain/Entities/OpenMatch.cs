using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// A confirmed booking opened to other players. The host joins automatically.
/// When it is full, new players go to a waiting list and move up when someone leaves.
/// </summary>
public class OpenMatch : BaseEntity
{
    private readonly List<MatchParticipant> _participants = [];

    // Required by EF Core. Use OpenMatch.Create(...) in code.
    private OpenMatch() { }

    public Guid BookingId { get; private set; }

    public Guid HostId { get; private set; }

    public int MaxPlayers { get; private set; }

    public MatchLevel Level { get; private set; }

    public decimal PricePerPlayer { get; private set; }

    public OpenMatchStatus Status { get; private set; }

    public IReadOnlyCollection<MatchParticipant> Participants => _participants.AsReadOnly();

    public int JoinedCount => _participants.Count(p => p.Status == ParticipantStatus.Joined);

    public static OpenMatch Create(
        Booking booking,
        Guid hostId,
        int maxPlayers,
        MatchLevel level,
        decimal pricePerPlayer,
        DateTime utcNow)
    {
        if (booking.Status != BookingStatus.Confirmed)
            throw new DomainException("Only a confirmed booking can be opened to other players.");

        if (booking.PlayerId != hostId)
            throw new DomainException("Only the player who made the booking can host the match.");

        if (maxPlayers is < 2 or > 22)
            throw new DomainException("Max players must be between 2 and 22.");

        if (pricePerPlayer < 0)
            throw new DomainException("Price per player cannot be negative.");

        var match = new OpenMatch
        {
            BookingId = booking.Id,
            HostId = hostId,
            MaxPlayers = maxPlayers,
            Level = level,
            PricePerPlayer = pricePerPlayer,
            Status = OpenMatchStatus.Open
        };

        match._participants.Add(new MatchParticipant(match.Id, hostId, ParticipantStatus.Joined, utcNow));
        return match;
    }

    /// <summary>Joins the match, or the waiting list when it is full. Returns the resulting status.</summary>
    public ParticipantStatus Join(Guid userId, DateTime utcNow)
    {
        if (Status == OpenMatchStatus.Closed)
            throw new DomainException("This match is closed.");

        if (_participants.Any(p => p.UserId == userId))
            throw new DomainException("You are already in this match.");

        var status = JoinedCount < MaxPlayers ? ParticipantStatus.Joined : ParticipantStatus.Waitlisted;
        _participants.Add(new MatchParticipant(Id, userId, status, utcNow));

        RefreshStatus();
        return status;
    }

    public void Leave(Guid userId)
    {
        if (userId == HostId)
            throw new DomainException("The host cannot leave. Close the match instead.");

        var participant = _participants.FirstOrDefault(p => p.UserId == userId)
            ?? throw new DomainException("You are not in this match.");

        var wasJoined = participant.Status == ParticipantStatus.Joined;
        _participants.Remove(participant);

        if (wasJoined)
        {
            // Move the longest-waiting player up.
            _participants
                .Where(p => p.Status == ParticipantStatus.Waitlisted)
                .OrderBy(p => p.JoinedAtUtc)
                .FirstOrDefault()?
                .Promote();
        }

        RefreshStatus();
    }

    public void Close()
    {
        Status = OpenMatchStatus.Closed;
    }

    private void RefreshStatus()
    {
        if (Status == OpenMatchStatus.Closed)
            return;

        Status = JoinedCount >= MaxPlayers ? OpenMatchStatus.Full : OpenMatchStatus.Open;
    }
}
