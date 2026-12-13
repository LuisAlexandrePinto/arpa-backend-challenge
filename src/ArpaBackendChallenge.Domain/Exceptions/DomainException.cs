namespace ArpaBackendChallenge.Domain.Exceptions;

/// <summary>
/// Thrown when an entity invariant or business validation rule is violated (mapped to HTTP 400).
/// </summary>
public class DomainException(string message) : Exception(message);
