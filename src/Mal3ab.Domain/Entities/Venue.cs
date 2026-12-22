using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>
/// Aggregate root for a place that has one or more pitches.
/// </summary>
public class Venue : BaseEntity
{
    private readonly List<Pitch> _pitches = [];
    private readonly List<VenueAmenity> _amenities = [];

    // Required by EF Core. Use Venue.Create(...) in code.
    private Venue() { }

    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string City { get; private set; } = string.Empty;

    public string Area { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    /// <summary>Local (Cairo) opening time. May be later than ClosesAt when the venue closes after midnight.</summary>
    public TimeOnly OpensAt { get; private set; }

    public TimeOnly ClosesAt { get; private set; }

    public VenueStatus Status { get; private set; } = VenueStatus.Pending;

    public IReadOnlyCollection<Pitch> Pitches => _pitches.AsReadOnly();

    public IReadOnlyCollection<VenueAmenity> Amenities => _amenities.AsReadOnly();

    public static Venue Create(
        Guid ownerId,
        string name,
        string? description,
        string city,
        string area,
        string address,
        double latitude,
        double longitude,
        TimeOnly opensAt,
        TimeOnly closesAt)
    {
        if (ownerId == Guid.Empty)
            throw new DomainException("Owner is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Venue name is required.");

        if (string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(area) || string.IsNullOrWhiteSpace(address))
            throw new DomainException("City, area and address are required.");

        if (latitude is < -90 or > 90)
            throw new DomainException("Latitude must be between -90 and 90.");

        if (longitude is < -180 or > 180)
            throw new DomainException("Longitude must be between -180 and 180.");

        if (opensAt == closesAt)
            throw new DomainException("Opening and closing time cannot be the same.");

        return new Venue
        {
            OwnerId = ownerId,
            Name = name.Trim(),
            Description = description?.Trim(),
            City = city.Trim(),
            Area = area.Trim(),
            Address = address.Trim(),
            Latitude = latitude,
            Longitude = longitude,
            OpensAt = opensAt,
            ClosesAt = closesAt
        };
    }

    public void Approve()
    {
        if (Status == VenueStatus.Approved)
            throw new DomainException("Venue is already approved.");

        Status = VenueStatus.Approved;
    }

    public void Suspend()
    {
        if (Status != VenueStatus.Approved)
            throw new DomainException("Only an approved venue can be suspended.");

        Status = VenueStatus.Suspended;
    }

    public Pitch AddPitch(string name, PitchFormat format, string surface)
    {
        if (_pitches.Any(p => p.Name.Equals(name?.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"A pitch named '{name}' already exists in this venue.");

        var pitch = new Pitch(Id, name, format, surface);
        _pitches.Add(pitch);
        return pitch;
    }

    public void AddAmenity(int amenityId)
    {
        if (_amenities.Any(a => a.AmenityId == amenityId))
            return;

        _amenities.Add(new VenueAmenity(Id, amenityId));
    }

    public void RemoveAmenity(int amenityId)
    {
        _amenities.RemoveAll(a => a.AmenityId == amenityId);
    }
}
