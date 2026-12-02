using AdventOfCode.Year2026.Day01;

namespace AdventOfCode.Year2026.Tests;

[Trait("Year", "2026")]
[Trait("Day", "01")]
[Trait("Day", "1")]
public sealed class Day01Tests : BaseDayTests<Day01Solver, Day01SolverOptions>
{
    protected override string DayInputsDirectory => "Day01";

    protected override Day01Solver CreateSolver(Day01SolverOptions options) => new(options);

    [Theory]
    [InlineData("example-input.txt", "186276")]
    [InlineData("my-input.txt", "485695285")]
    public void TestPart1(string inputFilename, string expectedResult)
        => BaseTestPart1(inputFilename, expectedResult);

    [Theory]
    [InlineData("example-input.txt", "", Skip = "Unsolved yet")]
    [InlineData("my-input.txt", "", Skip = "Unsolved yet")]
    public void TestPart2(string inputFilename, string expectedResult)
        => BaseTestPart2(inputFilename, expectedResult);
}
