namespace NostalgiaByte.Api.Exceptions;

internal sealed class ResourceConflictException(string code, string field, string message) : Exception(message)
{
    public string Code { get; } = code;
    public string Field { get; } = field;
}