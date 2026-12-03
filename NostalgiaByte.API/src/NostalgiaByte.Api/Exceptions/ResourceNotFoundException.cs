namespace NostalgiaByte.Api.Exceptions;

internal sealed class ResourceNotFoundException(string message) : Exception(message);