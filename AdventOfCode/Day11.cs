namespace AdventOfCode;

public sealed class Day11 : BaseDay
{
    private readonly Instruction[] _program;

    public Day11()
    {
        _program = File.ReadAllLines(InputFilePath)
            .Select(Instruction.Parse)
            .ToArray();
    }

    public override ValueTask<string> Solve_1()
    {
        return new ValueTask<string>(Solve1().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>(Solve2().ToString());
    }

    private long Solve1()
    {
        return _program.Aggregate(2026L, (current, instruction) => instruction.Apply(current));
    }

    private long Solve2()
    {
        var ranges = new List<Range> { new(2026, 2026) };
        for (var i = _program.Length - 1; i >= 0; i--)
            ranges = MergeOverlapping(_program[i].ValuesLeadingTo(ranges));

        return ranges.Sum(range => range.Amount);
    }

    private static List<Range> MergeOverlapping(List<Range> ranges)
    {
        var merged = new List<Range>();
        foreach (var range in ranges.OrderBy(range => range.Min))
            if (merged.Count > 0 && merged[^1].Union(range) is { } union)
                merged[^1] = union;
            else
                merged.Add(range);

        return merged;
    }

    private readonly record struct Range(long Min, long Max)
    {
        public static readonly Range All = new(long.MinValue, long.MaxValue);

        public long Amount => Max - Min + 1;

        public Range? Intersect(Range other)
        {
            var min = Math.Max(Min, other.Min);
            var max = Math.Min(Max, other.Max);
            return min <= max ? new Range(min, max) : null;
        }

        public Range? Union(Range other)
        {
            var min = Math.Min(Min, other.Min);
            var max = Math.Max(Max, other.Max);
            var touches = Math.Max(Min, other.Min) <= Math.Min(Max, other.Max) + 1;
            return touches ? new Range(min, max) : null;
        }
    }

    private sealed record Instruction(bool Subtract, long Value, char? ConditionOperator, long? ConditionThreshold)
    {
        public static Instruction Parse(string line)
        {
            // acc = acc + X [if acc < Y]
            // acc = X - acc [if acc > Y]
            var parts = line.Split(' ');
            var subtract = parts[2] != "acc";
            var value = long.Parse(subtract ? parts[2] : parts[4]);
            var hasCondition = parts.Length > 5;
            char? conditionOperator = hasCondition ? parts[7][0] : null;
            long? conditionThreshold = hasCondition ? long.Parse(parts[8]) : null;
            return new Instruction(subtract, value, conditionOperator, conditionThreshold);
        }

        public long Apply(long acc)
        {
            return ConditionOperator switch
            {
                '<' when acc >= ConditionThreshold => acc,
                '>' when acc <= ConditionThreshold => acc,
                _ => Subtract ? Value - acc : acc + Value
            };
        }

        public List<Range> ValuesLeadingTo(List<Range> targets)
        {
            var (runs, skipped) = (ConditionOperator, ConditionThreshold) switch
            {
                ('<', { } threshold) => (new Range(long.MinValue, threshold - 1), new Range(threshold, long.MaxValue)),
                ('>', { } threshold) => (new Range(threshold + 1, long.MaxValue), new Range(long.MinValue, threshold)),
                _ => (Range.All, (Range?)null)
            };

            var result = new List<Range>();
            foreach (var target in targets)
            {
                if (ReverseOperation(target).Intersect(runs) is { } changed)
                    result.Add(changed);

                if (skipped?.Intersect(target) is { } unchanged)
                    result.Add(unchanged);
            }

            return result;
        }

        private Range ReverseOperation(Range target)
        {
            return Subtract
                ? new Range(Value - target.Max, Value - target.Min)
                : new Range(target.Min - Value, target.Max - Value);
        }
    }
}