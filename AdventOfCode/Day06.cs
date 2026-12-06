namespace AdventOfCode;

public sealed class Day06 : BaseDay
{
    private readonly Dictionary<int, HashSet<int>> _wires = [];

    public Day06()
    {
        var input = File.ReadAllLines(InputFilePath);
        foreach (var line in input)
        {
            var parts = line.Split('-');
            var light = int.Parse(parts[0]);
            foreach (var neighbor in parts[1].Split(',').Select(int.Parse))
            {
                Connect(light, neighbor);
                Connect(neighbor, light);
            }
        }
    }

    public override ValueTask<string> Solve_1()
    {
        return new ValueTask<string>(Solve1().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>(Solve2());
    }

    private int Solve1()
    {
        var distancesPerCorner = Corners().Select(Distances).ToArray();

        return _wires.Keys.Single(light => distancesPerCorner.All(d => d[light] == distancesPerCorner[0][light]));
    }

    private string Solve2()
    {
        const int targetLight = 2026;

        var corners = Corners();
        var distancesFromOrigin = Distances(corners[0]);
        var sideLength = distancesFromOrigin.Values.Max() / 2;
        var xCorner = corners.First(corner => distancesFromOrigin[corner] == sideLength);
        var distancesFromXCorner = Distances(xCorner);

        var gridPositions = distancesFromOrigin.Keys.ToDictionary(
            light => light,
            light => ToGrid(distancesFromOrigin[light], distancesFromXCorner[light], sideLength));

        Point realPos1 = new(47, 30), realPos2 = new(29, 59), realPos3 = new(56, 35);

        var gridOrigin = gridPositions[1];
        var gridTo2 = gridPositions[2] - gridOrigin;
        var gridTo3 = gridPositions[3] - gridOrigin;
        var gridToTarget = gridPositions[targetLight] - gridOrigin;

        var basisArea = Point.Cross(gridTo2, gridTo3);
        var weightOf2 = Point.Cross(gridToTarget, gridTo3);
        var weightOf3 = Point.Cross(gridTo2, gridToTarget);

        var realTo2 = realPos2 - realPos1;
        var realTo3 = realPos3 - realPos1;
        var targetPosition = realPos1 + (realTo2 * weightOf2 + realTo3 * weightOf3) / basisArea;

        return $"{targetPosition.X},{targetPosition.Y}";
    }

    private static Point ToGrid(int distanceFromOrigin, int distanceFromXCorner, int sideLength)
    {
        var x = (distanceFromOrigin - distanceFromXCorner + sideLength) / 2;
        return new Point(x, distanceFromOrigin - x);
    }

    private int[] Corners()
    {
        return _wires.Keys.Where(light => _wires[light].Count == 2).ToArray();
    }

    private void Connect(int from, int to)
    {
        if (!_wires.TryGetValue(from, out var connected))
            _wires[from] = connected = [];

        connected.Add(to);
    }

    private Dictionary<int, int> Distances(int start)
    {
        var distances = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>([start]);

        while (queue.TryDequeue(out var light))
            foreach (var other in _wires[light].Where(other => distances.TryAdd(other, distances[light] + 1)))
                queue.Enqueue(other);

        return distances;
    }
}

public readonly record struct Point(int X, int Y)
{
    public static Point operator +(Point a, Point b)
    {
        return new Point(a.X + b.X, a.Y + b.Y);
    }

    public static Point operator -(Point a, Point b)
    {
        return new Point(a.X - b.X, a.Y - b.Y);
    }

    public static Point operator *(Point p, int n)
    {
        return new Point(p.X * n, p.Y * n);
    }

    public static Point operator /(Point p, int n)
    {
        return new Point(p.X / n, p.Y / n);
    }

    public static int Cross(Point a, Point b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
}