namespace NostalgiaByte.Application.Services;

internal static class ServiceInputExtensions
{
    public static string? NormalizeOptional(this string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
