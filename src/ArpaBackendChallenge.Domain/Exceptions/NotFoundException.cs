namespace ArpaBackendChallenge.Domain.Exceptions;

/// <summary>
/// Thrown when a requested entity cannot be found in the database (mapped to HTTP 404).
/// </summary>
public class NotFoundException(string entityName, object key) : Exception($"{entityName} with id '{key}' was not found.");