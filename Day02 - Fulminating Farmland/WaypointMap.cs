namespace AdventOfCode.Year2026.Day02;

internal sealed class WaypointMap
{
    private readonly Dictionary<WaypointPath, int> _waypointShortestDistanceMap;
    private readonly Dictionary<WaypointColor, List<WaypointDistance>> _waypointDistancesMap;

    private WaypointMap(Dictionary<WaypointPath, int> waypointShortestDistanceMap, Dictionary<WaypointColor, List<WaypointDistance>> waypointDistancesMap)
    {
        _waypointShortestDistanceMap = waypointShortestDistanceMap;
        _waypointDistancesMap = waypointDistancesMap;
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

        var waypointDistancesMap = waypointShortestDistanceMap
            .GroupBy(p => p.Key.From)
            .ToDictionary(
                keySelector: g => g.Key,
                elementSelector: g => g.Select(v => new WaypointDistance(v.Key.To, v.Value)).ToList());

        return new WaypointMap(waypointShortestDistanceMap, waypointDistancesMap);
    }

    public int GetShortestDistance(WaypointColor from, WaypointColor to)
    {
        var waypointPath = new WaypointPath(from, to);
        return _waypointShortestDistanceMap.GetValueOrDefault(waypointPath, int.MaxValue);
    }

    public List<WaypointDistance> GetWaypointDistances(WaypointColor waypointColor)
    {
        return _waypointDistancesMap.GetValueOrDefault(waypointColor)
            ?? throw new KeyNotFoundException($"No waypoint distances found for waypoint color {waypointColor}");
    }

    public readonly record struct WaypointPath(WaypointColor From, WaypointColor To);

    public readonly record struct WaypointDistance(WaypointColor To, int Distance);
}
