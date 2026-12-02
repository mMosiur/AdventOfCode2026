using AdventOfCode.Common;

namespace AdventOfCode.Year2026.Day02;

public sealed class Day02Solver : DaySolver<Day02SolverOptions>
{
    public override int Year => 2026;
    public override int Day => 2;
    public override string Title => "Fulminating Farmland";

    private readonly IReadOnlyList<WaypointColor> _robotProgram;

    public Day02Solver(Day02SolverOptions options) : base(options)
    {
        _robotProgram = InputReader.ReadInput(Input);
    }

    public Day02Solver(Action<Day02SolverOptions> configure) : this(DaySolverOptions.FromConfigureAction(configure))
    {
    }

    public Day02Solver() : this(new Day02SolverOptions())
    {
    }

    public override string SolvePart1()
    {
        var waypointMap = WaypointMap.BuildWaypointMap(Options.RepeatingWaypointColors);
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
        return "UNSOLVED";
    }
}
