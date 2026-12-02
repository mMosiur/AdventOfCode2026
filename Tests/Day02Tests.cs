using AdventOfCode.Year2026.Day02;

namespace AdventOfCode.Year2026.Tests;

[Trait("Year", "2026")]
[Trait("Day", "02")]
[Trait("Day", "2")]
public sealed class Day02Tests : BaseDayTests<Day02Solver, Day02SolverOptions>
{
    protected override string DayInputsDirectory => "Day02";

    protected override Day02Solver CreateSolver(Day02SolverOptions options) => new(options);

    [Theory]
    [InlineData("example-input-1.txt", "16")]
    [InlineData("example-input-2.txt", "11")]
    [InlineData("example-input-3.txt", "30")]
    [InlineData("example-input-4.txt", "35")]
    [InlineData("my-input.txt", "3337")]
    public void TestPart1(string inputFilename, string expectedResult)
        => BaseTestPart1(inputFilename, expectedResult);

    [Theory]
    [InlineData("example-input.txt", "", Skip = "Unsolved yet")]
    [InlineData("my-input.txt", "", Skip = "Unsolved yet")]
    public void TestPart2(string inputFilename, string expectedResult)
        => BaseTestPart2(inputFilename, expectedResult);
}
