using AdventOfCode.Common;

namespace AdventOfCode.Year2026.Day02;

public sealed class Day02Solver : DaySolver<Day02SolverOptions>
{
    public override int Year => 2026;
    public override int Day => 2;
    public override string Title => "Fulminating Farmland";

    private readonly IReadOnlyList<WaypointColor> _robotProgram;

    private readonly Lazy<WaypointMap> _waypointMap;

    public Day02Solver(Day02SolverOptions options) : base(options)
    {
        _robotProgram = InputReader.ReadInput(Input);
        _waypointMap = new(() => WaypointMap.BuildWaypointMap(Options.RepeatingWaypointColors));
    }

    public Day02Solver(Action<Day02SolverOptions> configure) : this(DaySolverOptions.FromConfigureAction(configure))
    {
    }

    public Day02Solver() : this(new Day02SolverOptions())
    {
    }

    public override string SolvePart1()
    {
        var waypointMap = _waypointMap.Value;
        int totalDistance = 0;

        var prevWaypoint = WaypointColors.ParseWaypointColor(Options.RepeatingWaypointColors[0]);
        foreach (var nextWaypoint in _robotProgram)
        {
            totalDistance += waypointMap.GetShortestDistance(prevWaypoint, nextWaypoint);
            prevWaypoint = nextWaypoint;
        }

        return totalDistance.ToString();
    }

    public override string SolvePart2()
    {
        int totalDistance = 0;
        var waypointMap = _waypointMap.Value;
        var rearrangedProgram = new List<WaypointColor>(_robotProgram.Count);
        var waypointPool = _robotProgram
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());

        var currentWaypoint = WaypointColors.ParseWaypointColor(Options.RepeatingWaypointColors[0]);

        while (rearrangedProgram.Count < _robotProgram.Count)
        {
            var waypointDistances = waypointMap.GetWaypointDistances(currentWaypoint);
            var (nextWaypoint, distance) = waypointDistances
                .OrderByDescending(wd => wd.Distance)
                .First(wd => waypointPool.GetValueOrDefault(wd.To) > 0);

            rearrangedProgram.Add(nextWaypoint);
            waypointPool[nextWaypoint]--;
            totalDistance += distance;
            currentWaypoint = nextWaypoint;
        }

        return totalDistance.ToString();
    }
}
