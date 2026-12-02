namespace AdventOfCode.Year2026.Day02;

internal sealed class WaypointMap
{
    private readonly Dictionary<WaypointPath, int> _waypointShortestDistanceMap;

    private WaypointMap(Dictionary<WaypointPath, int> waypointShortestDistanceMap)
    {
        _waypointShortestDistanceMap = waypointShortestDistanceMap;
    }

    public static WaypointMap BuildWaypointMap(string repeatingWaypointColors)
    {
        var waypointShortestDistanceMap = new Dictionary<WaypointPath, int>();
        var waypointColors = repeatingWaypointColors.Select(WaypointColors.ParseWaypointColor).ToArray();
        for (int i = 0; i < waypointColors.Length; i++)
        {
            for (int j = 0; j < waypointColors.Length; j++)
            {
                int distance = j - i;
                if (distance <= 0) distance += waypointColors.Length;
                var waypointPath = new WaypointPath(waypointColors[i], waypointColors[j]);

                if (waypointShortestDistanceMap.TryGetValue(waypointPath, out int previousShortestDistance)
                 && previousShortestDistance <= distance)
                {
                    continue;
                }

                waypointShortestDistanceMap[waypointPath] = distance;
            }
        }

        return new WaypointMap(waypointShortestDistanceMap);
    }

    public int GetShortestDistance(WaypointColor from, WaypointColor to)
    {
        var waypointPath = new WaypointPath(from, to);
        return _waypointShortestDistanceMap.GetValueOrDefault(waypointPath, int.MaxValue);
    }

    private readonly record struct WaypointPath(WaypointColor From, WaypointColor To);
}
