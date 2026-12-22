using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

/// <summary>Lookup item such as "Floodlights" or "Parking". Uses an int key, so it does not inherit BaseEntity.</summary>
public class Amenity
{
    // Required by EF Core.
    private Amenity() { }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public static Amenity Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Amenity name is required.");

        return new Amenity { Name = name.Trim() };
    }
}
