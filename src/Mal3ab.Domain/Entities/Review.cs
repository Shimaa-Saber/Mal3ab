using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

public class Review : BaseEntity
{
    // Required by EF Core.
    private Review() { }

    public Guid BookingId { get; private set; }

    public Guid PlayerId { get; private set; }

    /// <summary>Denormalized from Booking -> Pitch -> Venue to make venue rating queries simple.</summary>
    public Guid VenueId { get; private set; }

    public int Rating { get; private set; }

    public string? Comment { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Review Create(Booking booking, Guid venueId, int rating, string? comment, DateTime utcNow)
    {
        if (booking.Status != BookingStatus.Completed)
            throw new DomainException("You can only review a completed booking.");

        if (rating is < 1 or > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        return new Review
        {
            BookingId = booking.Id,
            PlayerId = booking.PlayerId,
            VenueId = venueId,
            Rating = rating,
            Comment = comment?.Trim(),
            CreatedAtUtc = utcNow
        };
    }
}
