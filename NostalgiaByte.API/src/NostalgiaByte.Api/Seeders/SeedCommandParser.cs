namespace NostalgiaByte.Api.Seeders;

public enum SeedMode
{
    None,
    Minimal,
    Full
}

public sealed record SeedCommandOptions(SeedMode Mode, int Count);

public static class SeedCommandParser
{
    public static SeedCommandOptions? Parse(string[] args)
    {
        if (args.Length == 0 || !string.Equals(args[0], "seed", StringComparison.OrdinalIgnoreCase))
            return null;

        var mode = SeedMode.Minimal;
        var count = 100;
        for (var index = 1; index < args.Length; index++)
        {
            if (string.Equals(args[index], "--mode", StringComparison.OrdinalIgnoreCase) &&
                index + 1 < args.Length && Enum.TryParse<SeedMode>(args[index + 1], true, out var parsedMode) &&
                Enum.IsDefined(parsedMode))
            {
                mode = parsedMode;
                index++;
            }
            else if (string.Equals(args[index], "--count", StringComparison.OrdinalIgnoreCase) &&
                index + 1 < args.Length && int.TryParse(args[index + 1], out var parsedCount) &&
                parsedCount is > 0 and <= 1000)
            {
                count = parsedCount;
                index++;
            }
            else
            {
                throw new ArgumentException($"Invalid seed argument '{args[index]}'. Use seed [--mode None|Minimal|Full] [--count 1-1000].");
            }
        }

        return new SeedCommandOptions(mode, count);
    }
}