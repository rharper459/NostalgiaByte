namespace NostalgiaByte.Application.Exceptions;

public sealed class ResourceConflictException(string code, string field, string message) : Exception(message)
{
    public string Code { get; } = code;
    public string Field { get; } = field;
}