namespace Mal3ab.Domain.Entities;

/// <summary>Join entity for the many-to-many between Venue and Amenity. Composite key (VenueId, AmenityId).</summary>
public class VenueAmenity
{
    // Required by EF Core.
    private VenueAmenity() { }

    // Only the Venue aggregate can create it.
    internal VenueAmenity(Guid venueId, int amenityId)
    {
        VenueId = venueId;
        AmenityId = amenityId;
    }

    public Guid VenueId { get; private set; }

    public int AmenityId { get; private set; }

    public Amenity? Amenity { get; private set; }
}
