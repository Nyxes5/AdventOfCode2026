namespace AdventOfCode;

public sealed class Day01 : BaseDay
{
    private readonly int[] _ids;

    public Day01()
    {
        _ids = File.ReadAllText(InputFilePath)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private long Solve1()
    {
        return _ids
            .CountBy(id => id)
            .OrderByDescending(kv => kv.Value)
            .Take(3)
            .Aggregate(1L, (product, kv) => product * kv.Key);
    }

    private long Solve2()
    {
        return _ids
            .CountBy(id => id)
            .OrderBy(kv => kv.Value)
            .Take(3)
            .Aggregate(1L, (product, kv) => product * kv.Key);
    }

}
