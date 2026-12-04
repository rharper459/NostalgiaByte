namespace NostalgiaByte.Application.Exceptions;

public sealed class ResourceNotFoundException(string message) : Exception(message);