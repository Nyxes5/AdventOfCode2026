namespace AdventOfCode;

public sealed class Day05 : BaseDay
{
    private readonly string[] _buttons;

    public Day05()
    {
        _buttons = File.ReadAllText(InputFilePath)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(b => b.Trim('[', ']'))
            .ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private int Solve1() => SumReachable(maxPresses: 3);

    private int Solve2() => SumReachable(maxValue: 9999);

    private int SumReachable(int? maxPresses = null, int? maxValue = null)
    {
        var reachable = new HashSet<int> { 0 };
        var frontier = new List<int> { 0 };

        for (var press = 0; (maxPresses is null || press < maxPresses) && frontier.Count > 0; press++)
        {
            var nextFrontier = new List<int>();
            foreach (var value in frontier)
            {
                foreach (var button in _buttons)
                {
                    var result = Press(value, button);
                    if ((maxValue is null || result <= maxValue) && reachable.Add(result))
                        nextFrontier.Add(result);
                }
            }

            frontier = nextFrontier;
        }

        return reachable.Sum();
    }

    private static int Press(int value, string button) => button switch
    {
        "oct" => int.Parse(Convert.ToString(value, 8)),
        "bksp" => value / 10,
        ['*', .. var multiplier] => value * int.Parse(multiplier),
        ['/', .. var divider] => value / int.Parse(divider),
        _ when button.Split("->") is [var from, var to] => int.Parse(value.ToString().Replace(from, to)),
        _ => int.Parse(value + button),
    };
}
