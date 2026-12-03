namespace NostalgiaByte.Api.Exceptions;

internal sealed class DomainValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}