namespace AdventOfCode;

public sealed class Day07 : BaseDay
{
    private readonly Dictionary<string, Row> _solved = [];

    public Day07()
    {
        var input = File.ReadAllLines(InputFilePath);
        foreach (var line in input)
            AddRow(Parse(line.Split(' ')));
    }

    public override ValueTask<string> Solve_1()
    {
        return new ValueTask<string>(Locate("SHOVEL"));
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>(Locate("X"));
    }

    private string Locate(string name)
    {
        return !_solved.TryGetValue(name, out var solution)
            ? throw new InvalidOperationException($"{name} could not be solved")
            : solution.ToString();
    }

    private static Row Parse(string[] words)
    {
        var name = words[0];
        return words[2..] switch
        {
            ["at", var coords] => new Row(new Dictionary<string, double> { [name] = 1 }, ParsePoint(coords)),
            [var offset, "from", var other] => new Row(new Dictionary<string, double> { [name] = 1, [other] = -1 },
                ParsePoint(offset)),
            ["between", var a, "and", var b] => new Row(new Dictionary<string, double> { [name] = 2 }, (0, 0))
                .Add(a, -1).Add(b, -1),
            var unknown => throw new FormatException(
                $"Unknown instruction for {name}: {string.Join(' ', unknown ?? [])}")
        };
    }

    private void AddRow(Row row)
    {
        foreach (var pivot in row.Terms.Keys.Where(_solved.ContainsKey).ToArray())
            if (row.Terms.TryGetValue(pivot, out var multiplier))
                row.Subtract(_solved[pivot], multiplier);

        if (row.Terms.Count == 0)
            return;

        var (newPivot, coefficient) = row.Terms.First();
        row.Scale(1 / coefficient);

        foreach (var existing in _solved.Values)
            if (existing.Terms.TryGetValue(newPivot, out var factor))
                existing.Subtract(row, factor);

        _solved[newPivot] = row;
    }

    private static (double X, double Y) ParsePoint(string text)
    {
        var parts = text.Split(',');
        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private sealed class Row(Dictionary<string, double> terms, (double X, double Y) constant)
    {
        public Dictionary<string, double> Terms { get; } = terms;
        public double X { get; private set; } = constant.X;
        public double Y { get; private set; } = constant.Y;

        public Row Add(string name, double coefficient)
        {
            var sum = Terms.GetValueOrDefault(name) + coefficient;
            if (sum == 0)
                Terms.Remove(name);
            else
                Terms[name] = sum;
            return this;
        }

        public void Subtract(Row other, double factor)
        {
            foreach (var (name, coefficient) in other.Terms)
                Add(name, -factor * coefficient);
            X -= factor * other.X;
            Y -= factor * other.Y;
        }

        public void Scale(double factor)
        {
            foreach (var name in Terms.Keys.ToArray())
                Terms[name] *= factor;
            X *= factor;
            Y *= factor;
        }

        public override string ToString()
        {
            return $"{X},{Y}";
        }
    }
}