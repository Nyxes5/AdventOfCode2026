using AdventOfCode.Common;

namespace AdventOfCode;

public sealed class Day12 : BaseDay
{
    private const char Workshop = 'T';
    private const int Expansions = 8;

    private const int Up = 0, Right = 1, Down = 2, Left = 3;
    private static readonly Point[] Steps = [new(0, -1), new(1, 0), new(0, 1), new(-1, 0)];

    private readonly Dictionary<char, Room> _rooms;

    public Day12()
    {
        _rooms = File.ReadAllText(InputFilePath)
            .Split("Room \"", StringSplitOptions.RemoveEmptyEntries)
            .Select(Room.Parse)
            .ToDictionary(room => room.Name);
    }

    public override ValueTask<string> Solve_1()
    {
        return new ValueTask<string>(Solve1().ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("Complete!");
    }

    private long Solve1()
    {
        var blocks = _rooms.Values.ToDictionary(room => room.Name, MundaneBlock);
        long childSize = 1;
        for (var level = 1; level <= Expansions + 1; level++)
        {
            var children = blocks;
            blocks = _rooms.Values.ToDictionary(room => room.Name, room => ExpandedBlock(room, children, childSize));
            childSize *= _rooms[Workshop].Size;
        }

        return blocks[Workshop].Distances[Left, Right] ??
               throw new InvalidOperationException("There is no way through the workshop.");
    }

    #region Mundane rooms

    private static Block MundaneBlock(Room room)
    {
        var middle = room.Size / 2;
        var last = room.Size - 1;
        Point[] doors = [new(middle, 0), new(last, middle), new(middle, last), new(0, middle)];

        var distances = new long?[4, 4];
        for (var from = 0; from < 4; from++)
        {
            var reached = DistancesFrom(doors[from], current => Steps
                .Select(step => current + step)
                .Where(next => InBounds(next, room.Size) && room.Walls[next.Y][next.X] != '#')
                .Select(next => (next, 1L)));
            for (var to = 0; to < 4; to++)
                distances[from, to] = reached.TryGetValue(doors[to], out var distance) ? distance : null;
        }

        return Block.FromDoorways([Up, Right, Down, Left], [0, 0, 0, 0], distances);
    }

    #endregion

    #region Expanded rooms

    private static Block ExpandedBlock(Room room, Dictionary<char, Block> children, long childSize)
    {
        var sides = new List<int>();
        var offsets = new List<long>();
        var nodes = new List<(Point Cell, int Side)>();
        for (var side = 0; side < 4; side++)
        for (var along = 0; along < room.Size; along++)
        {
            var cell = EdgeCell(side, along, room.Size);
            if (ChildAt(room, children, cell).Doors[side] is not { } offset) continue;
            sides.Add(side);
            offsets.Add(along * childSize + offset);
            nodes.Add((cell, side));
        }

        var distances = new long?[nodes.Count, nodes.Count];
        for (var from = 0; from < nodes.Count; from++)
        {
            var reached = DistancesFrom(nodes[from], node => Neighbours(room, children, node));
            for (var to = 0; to < nodes.Count; to++)
                distances[from, to] = reached.TryGetValue(nodes[to], out var distance) ? distance : null;
        }

        return Block.FromDoorways(sides.ToArray(), offsets.ToArray(), distances);
    }

    private static IEnumerable<((Point Cell, int Side), long)> Neighbours(
        Room room, Dictionary<char, Block> children, (Point Cell, int Side) node)
    {
        var (cell, side) = node;
        var child = ChildAt(room, children, cell);

        for (var other = 0; other < 4; other++)
            if (other != side && child.Distances[side, other] is { } through)
                yield return ((cell, other), through);

        var neighbour = cell + Steps[side];
        if (!InBounds(neighbour, room.Size)) yield break;
        var opposite = (side + 2) % 4;
        if (child.Doors[side] is { } offset && ChildAt(room, children, neighbour).Doors[opposite] == offset)
            yield return ((neighbour, opposite), 1);
    }

    private static Point EdgeCell(int side, int along, int size)
    {
        return side switch
        {
            Up => new Point(along, 0),
            Right => new Point(size - 1, along),
            Down => new Point(along, size - 1),
            _ => new Point(0, along)
        };
    }

    private static Block ChildAt(Room room, Dictionary<char, Block> children, Point cell)
    {
        return children[room.Layout[cell.Y][cell.X]];
    }

    #endregion

    #region Common

    private static Dictionary<TNode, long> DistancesFrom<TNode>(
        TNode start, Func<TNode, IEnumerable<(TNode, long)>> neighbours) where TNode : notnull
    {
        var distanceTo = new Dictionary<TNode, long> { [start] = 0 };
        var queue = new PriorityQueue<TNode, long>([(start, 0L)]);
        while (queue.TryDequeue(out var current, out var distance))
        {
            if (distance > distanceTo[current]) continue;
            foreach (var (next, cost) in neighbours(current))
            {
                if (distanceTo.TryGetValue(next, out var known) && known <= distance + cost) continue;
                distanceTo[next] = distance + cost;
                queue.Enqueue(next, distance + cost);
            }
        }

        return distanceTo;
    }

    private static bool InBounds(Point point, int size)
    {
        return point.X >= 0 && point.Y >= 0 && point.X < size && point.Y < size;
    }

    #endregion

    #region Types

    private sealed record Room(char Name, string[] Layout, string[] Walls)
    {
        public int Size => Layout.Length;

        public static Room Parse(string block)
        {
            var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var size = (lines.Length - 1) / 2;
            return new Room(lines[0][0], lines[1..(size + 1)], lines[(size + 1)..]);
        }
    }

    private sealed record Block(long?[] Doors, long?[,] Distances)
    {
        public static Block FromDoorways(int[] sides, long[] offsets, long?[,] distances)
        {
            var doors = new long?[4];
            var candidateOnSide = new int[4];
            for (var candidate = 0; candidate < sides.Length; candidate++)
            {
                var leadsSomewhere = false;
                for (var other = 0; other < sides.Length; other++)
                    if (other != candidate && distances[candidate, other] is not null)
                        leadsSomewhere = true;
                if (!leadsSomewhere) continue;

                if (doors[sides[candidate]] is not null)
                    throw new InvalidOperationException("Expected at most one usable doorway per side.");
                doors[sides[candidate]] = offsets[candidate];
                candidateOnSide[sides[candidate]] = candidate;
            }

            var sideDistances = new long?[4, 4];
            for (var from = 0; from < 4; from++)
            for (var to = 0; to < 4; to++)
                sideDistances[from, to] = doors[from] is not null && doors[to] is not null
                    ? distances[candidateOnSide[from], candidateOnSide[to]]
                    : null;

            return new Block(doors, sideDistances);
        }
    }

    #endregion
}