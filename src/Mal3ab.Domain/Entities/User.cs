using Mal3ab.Domain.Common;
using Mal3ab.Domain.Enums;
using Mal3ab.Domain.Exceptions;

namespace Mal3ab.Domain.Entities;

public class User : BaseEntity
{
    // Required by EF Core. Use User.Create(...) in code.
    private User() { }

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static User Create(
        string fullName,
        string email,
        string phone,
        string passwordHash,
        UserRole role,
        DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("A valid email is required.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainException("Phone number is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        return new User
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Phone = phone.Trim(),
            PasswordHash = passwordHash,
            Role = role,
            CreatedAtUtc = utcNow
        };
    }
}
