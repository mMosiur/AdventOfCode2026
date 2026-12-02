using AdventOfCode.Common;

namespace AdventOfCode.Year2026.Day01;

public sealed class Day01Solver : DaySolver<Day01SolverOptions>
{
    public override int Year => 2026;
    public override int Day => 1;
    public override string Title => "Dusty Shed";

    private readonly IReadOnlyList<int> _idList;

    public Day01Solver(Day01SolverOptions options) : base(options)
    {
        _idList = [.. InputLines.Select(int.Parse)];
    }

    public Day01Solver(Action<Day01SolverOptions> configure) : this(DaySolverOptions.FromConfigureAction(configure))
    {
    }

    public Day01Solver() : this(new Day01SolverOptions())
    {
    }

    public override string SolvePart1()
    {
        var topIds = _idList
            .GroupBy(num => num)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .ToArray();

        long result = (long)topIds[0].Key * topIds[1].Key * topIds[2].Key;

        return result.ToString();
    }

    public override string SolvePart2()
    {
        var lowestIds = _idList
            .GroupBy(num => num)
            .OrderBy(group => group.Count())
            .Take(3)
            .ToArray();

        long result = (long)lowestIds[0].Key * lowestIds[1].Key * lowestIds[2].Key;

        return result.ToString();
    }
}
