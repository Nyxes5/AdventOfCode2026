namespace AdventOfCode;

public sealed class Day02 : BaseDay
{
    private readonly int[] _program;

    public Day02()
    {
        const string colors = "roygbv";
        _program = File.ReadAllText(InputFilePath)
            .Select(c => colors.IndexOf(c))
            .Where(color => color >= 0)
            .ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private int Solve1()
    {
        var distance = 0;
        var current = 0;

        foreach (var color in _program)
        {
            distance += Distance(current, color);
            current = color;
        }

        return distance;
    }

    private int Solve2()
    {
        // Going to same color is the furthest distance, starting at red going backwards
        var colorCounts = new int[6];
        foreach (var color in _program)
            colorCounts[color]++;
        
        int[] visitOrder = [0, 5, 4, 3, 2, 1];

        var distance = 0;
        var current = 0;
        foreach (var color in visitOrder)
        {
            if (colorCounts[color] == 0)
                continue;

            distance += Distance(current, color) + (colorCounts[color] - 1) * 6;
            current = color;
        }

        return distance;
    }

    // r(0) -> r(0) = 6, o(1) -> g(3) = 2, b(4) -> o(1) = 3
    private static int Distance(int from, int to)
    {
        var distance = to - from;
        if (distance <= 0)
            distance += 6;
        return distance;
    }
}
