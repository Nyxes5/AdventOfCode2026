namespace AdventOfCode;

public sealed class Day00 : BaseDay
{
    private readonly string _input;

    public Day00()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private int Solve1()
    {
        return 0;
    }

    private int Solve2()
    {
        return 0;
    }
}
