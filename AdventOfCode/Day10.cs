using AdventOfCode.Common;

namespace AdventOfCode;

public sealed class Day10 : BaseDay
{
    // 0 = up, 1 = right, 2 = down, 3 = left
    private static readonly Point[] Steps = [new(0, -1), new(1, 0), new(0, 1), new(-1, 0)];

    private readonly string[][] _regions;

    public Day10()
    {
        _regions = File.ReadAllText(InputFilePath)
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(block => block.Split('\n', StringSplitOptions.RemoveEmptyEntries))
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
        return _regions.Aggregate(1L, (product, region) => product * MinInstructions(region));
    }

    private long Solve2()
    {
        return _regions.Aggregate(1L, (product, region) => product * MinBroadcastInstructions(region));
    }

    #region Common

    private static List<Point> FindAll(string[] grid, char target)
    {
        var result = new List<Point>();
        for (var row = 0; row < grid.Length; row++)
        for (var col = 0; col < grid[row].Length; col++)
            if (grid[row][col] == target)
                result.Add(new Point(col, row));
        return result;
    }

    private static char Tile(string[] grid, Point point)
    {
        return grid[point.Y][point.X];
    }

    #endregion

    #region Part 1

    private static int MinInstructions(string[] grid)
    {
        var shelters = FindAll(grid, 'S');
        return FindAll(grid, '@')
            .Select(robot => DistancesFrom(grid, robot))
            .Sum(distanceTo => shelters.Where(distanceTo.ContainsKey).Min(shelter => distanceTo[shelter]));
    }

    private static Dictionary<Point, int> DistancesFrom(string[] grid, Point start)
    {
        var distanceTo = new Dictionary<Point, int> { [start] = 0 };
        var frontier = new Queue<Point>([start]);
        while (frontier.Count > 0)
        {
            var current = frontier.Dequeue();
            foreach (var step in Steps)
            {
                var next = current + step;
                if (Tile(grid, next) == '#' || distanceTo.ContainsKey(next)) continue;
                distanceTo[next] = distanceTo[current] + 1;
                frontier.Enqueue(next);
            }
        }

        return distanceTo;
    }

    #endregion

    #region Part 2

    private static int MinBroadcastInstructions(string[] grid)
    {
        var mazes = FindAll(grid, '@').Select(robot => new Maze(grid, robot)).ToArray();
        var groups = Combinations(mazes.Length, Math.Min(3, mazes.Length))
            .Select(group => new GroupDistances(mazes, group))
            .ToArray();

        var goal = Encode(mazes, mazes.Select(maze => maze.Shelter).ToArray());
        var start = new int[mazes.Length];
        var visited = new HashSet<long>();
        var queue = new PriorityQueue<(int[] Positions, int Instructions), int>();
        queue.Enqueue((start, 0), Estimate(groups, start));

        while (queue.TryDequeue(out var current, out _))
        {
            var key = Encode(mazes, current.Positions);
            if (key == goal) return current.Instructions;
            if (!visited.Add(key)) continue;

            for (var direction = 0; direction < Steps.Length; direction++)
            {
                var next = mazes.Select((maze, robot) => maze.Next[current.Positions[robot]][direction]).ToArray();
                var estimate = Estimate(groups, next);
                if (estimate == int.MaxValue || visited.Contains(Encode(mazes, next))) continue;

                queue.Enqueue((next, current.Instructions + 1), current.Instructions + 1 + estimate);
            }
        }

        throw new InvalidOperationException("The robots can never all reach their shelters.");
    }

    private static int Estimate(GroupDistances[] groups, int[] positions)
    {
        return groups.Max(group => group.Remaining(positions));
    }

    private static long Encode(Maze[] mazes, int[] positions)
    {
        long key = 0;
        for (var robot = 0; robot < mazes.Length; robot++)
            key = key * mazes[robot].Size + positions[robot];
        return key;
    }

    private static List<int[]> Combinations(int count, int size)
    {
        if (size == 0) return [[]];

        var result = new List<int[]>();
        for (var last = size - 1; last < count; last++)
            foreach (var rest in Combinations(last, size - 1))
                result.Add([.. rest, last]);
        return result;
    }

    private sealed class Maze
    {
        public Maze(string[] grid, Point robot)
        {
            var cells = new List<Point> { robot };
            var index = new Dictionary<Point, int> { [robot] = 0 };
            for (var i = 0; i < cells.Count; i++)
                foreach (var step in Steps)
                {
                    var neighbour = cells[i] + step;
                    if (Tile(grid, neighbour) == '#' || index.ContainsKey(neighbour)) continue;
                    index[neighbour] = cells.Count;
                    cells.Add(neighbour);
                }

            Size = cells.Count;
            Shelter = cells.FindIndex(cell => Tile(grid, cell) == 'S');
            Next = cells
                .Select((cell, i) => Steps
                    .Select(step => index.GetValueOrDefault(cell + step, i))
                    .ToArray())
                .ToArray();
        }

        public int Size { get; }
        public int Shelter { get; }

        public int[][] Next { get; }
    }

    private sealed class GroupDistances
    {
        private readonly int[] _distances;
        private readonly Maze[] _mazes;
        private readonly int[] _robots;

        public GroupDistances(Maze[] allMazes, int[] robots)
        {
            _robots = robots;
            _mazes = robots.Select(robot => allMazes[robot]).ToArray();

            var stateCount = _mazes.Aggregate(1, (product, maze) => product * maze.Size);
            var predecessors = new List<int>[stateCount];
            for (var state = 0; state < stateCount; state++)
            {
                var positions = Decode(state);
                for (var direction = 0; direction < Steps.Length; direction++)
                {
                    var next = Encode(_mazes, _mazes.Select((maze, i) => maze.Next[positions[i]][direction]).ToArray());
                    (predecessors[next] ??= []).Add(state);
                }
            }

            _distances = new int[stateCount];
            Array.Fill(_distances, int.MaxValue);
            var goal = (int)Encode(_mazes, _mazes.Select(maze => maze.Shelter).ToArray());
            _distances[goal] = 0;
            var queue = new Queue<int>([goal]);
            while (queue.Count > 0)
            {
                var state = queue.Dequeue();
                foreach (var previous in predecessors[state] ?? [])
                {
                    if (_distances[previous] != int.MaxValue) continue;
                    _distances[previous] = _distances[state] + 1;
                    queue.Enqueue(previous);
                }
            }
        }

        public int Remaining(int[] positions)
        {
            return _distances[Encode(_mazes, _robots.Select(robot => positions[robot]).ToArray())];
        }

        private int[] Decode(int state)
        {
            var positions = new int[_mazes.Length];
            for (var i = _mazes.Length - 1; i >= 0; i--)
            {
                positions[i] = state % _mazes[i].Size;
                state /= _mazes[i].Size;
            }

            return positions;
        }
    }

    #endregion
}