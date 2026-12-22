namespace Mal3ab.Domain.Exceptions;

/// <summary>
/// Thrown when a business rule inside the domain is violated.
/// The API layer maps it to HTTP 422.
/// </summary>
public class DomainException(string message) : Exception(message);
