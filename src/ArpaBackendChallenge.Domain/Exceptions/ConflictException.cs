namespace ArpaBackendChallenge.Domain.Exceptions;

/// <summary>
/// Thrown when an operation conflicts with existing data, such as deleting a ProductType still in use (mapped to HTTP 409).
/// </summary>
public class ConflictException(string message) : Exception(message);
