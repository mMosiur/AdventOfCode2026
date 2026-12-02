namespace AdventOfCode.Year2026.Day02;

public enum WaypointColor
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Violet
}

public static class WaypointColors
{
    public static WaypointColor ParseWaypointColor(char c)
        => c switch
        {
            'r' => WaypointColor.Red,
            'o' => WaypointColor.Orange,
            'y' => WaypointColor.Yellow,
            'g' => WaypointColor.Green,
            'b' => WaypointColor.Blue,
            'v' => WaypointColor.Violet,
            _ => throw new ArgumentException("Invalid waypoint color")
        };
}
