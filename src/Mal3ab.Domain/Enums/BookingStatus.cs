namespace Mal3ab.Domain.Enums;

public enum BookingStatus
{
    /// <summary>Slot is held while the player pays.</summary>
    Pending = 1,
    Confirmed = 2,
    Cancelled = 3,
    /// <summary>The hold ran out before payment.</summary>
    Expired = 4,
    Completed = 5
}
