namespace AdventOfCode.Year2026.Day02;

internal static class InputReader
{
    public static WaypointColor[] ReadInput(string input)
    {
        return [.. input.Trim().Select(WaypointColors.ParseWaypointColor)];
    }
}
