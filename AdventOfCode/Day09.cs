namespace AdventOfCode;

public sealed class Day09 : BaseDay
{
    // 0 = up, 1 = right, 2 = down, 3 = left
    private static readonly (int Row, int Col)[] Steps = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    private static readonly Dictionary<char, (bool[] Sides, int Cost)> Shapes = new()
    {
        ['|'] = ([true, false, true, false], 2),
        ['-'] = ([false, true, false, true], 3),
        ['F'] = ([false, true, true, false], 5),
        ['7'] = ([false, false, true, true], 7),
        ['L'] = ([true, true, false, false], 11),
        ['J'] = ([true, false, false, true], 13)
    };

    private readonly string[] _grid;

    public Day09()
    {
        _grid = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private long Solve1()
    {
        var board = new Board(_grid, singleLoop: false);
        board.Deduce();
        return board.PrintTime();
    }

    private long Solve2()
    {
        var board = new Board(_grid, singleLoop: true);
        board.Deduce();
        return board.PrintTime();
    }

    private enum Side
    {
        Unknown,
        Connected,
        Cut
    }

    private sealed class Board
    {
        private readonly string[] _grid;
        private readonly int _rows, _cols;
        private readonly bool _singleLoop;
        private readonly int _traceCount;

        // Row, Col, Side (0 = up, 1 = right, 2 = down, 3 = left)
        private readonly Side[,,] _sides;

        private readonly (int Row, int Col)[,] _otherEnd;

        private int _connections;
        private readonly Queue<(int Row, int Col)> _toCheck = new();

        public Board(string[] grid, bool singleLoop)
        {
            _grid = grid;
            _rows = grid.Length;
            _cols = grid[0].Length;
            _singleLoop = singleLoop;
            _sides = new Side[_rows, _cols, 4];
            _otherEnd = new (int, int)[_rows, _cols];

            for (var row = 0; row < _rows; row++)
            {
                for (var col = 0; col < _cols; col++)
                {
                    _otherEnd[row, col] = (row, col);
                    if (IsTrace(row, col))
                    {
                        _traceCount++;
                        _toCheck.Enqueue((row, col));
                    }

                    for (var side = 0; side < 4; side++)
                        if (!IsTrace(row, col) || !IsTrace(row + Steps[side].Row, col + Steps[side].Col))
                            _sides[row, col, side] = Side.Cut;
                }
            }

            for (var row = 0; row < _rows; row++)
            {
                for (var col = 0; col < _cols; col++)
                {
                    if (!Shapes.TryGetValue(Tile(row, col), out var shape)) continue;
                    
                    for (var side = 0; side < 4; side++)
                        Set(row, col, side, shape.Sides[side] ? Side.Connected : Side.Cut);
                }
            }
        }

        public void Deduce()
        {
            while (_toCheck.Count > 0)
            {
                var (row, col) = _toCheck.Dequeue();
                var connected = 0;
                var unknown = 0;
                for (var side = 0; side < 4; side++)
                    switch (_sides[row, col, side])
                    {
                        case Side.Connected:
                            connected++;
                            break;
                        case Side.Unknown:
                            unknown++;
                            break;
                    }

                if (unknown == 0) continue;
                if (connected == 2) SetUnknownSides(row, col, Side.Cut);
                else if (connected + unknown == 2) SetUnknownSides(row, col, Side.Connected);
            }
        }

        private void Set(int row, int col, int side, Side value)
        {
            if (_sides[row, col, side] != Side.Unknown) return;

            var neighbourRow = row + Steps[side].Row;
            var neighbourCol = col + Steps[side].Col;
            _sides[row, col, side] = value;
            _sides[neighbourRow, neighbourCol, (side + 2) % 4] = value;
            _toCheck.Enqueue((row, col));
            _toCheck.Enqueue((neighbourRow, neighbourCol));

            if (value == Side.Connected && _singleLoop) JoinPaths((row, col), (neighbourRow, neighbourCol));
        }

        public long PrintTime()
        {
            long total = 0;
            for (var row = 0; row < _rows; row++)
            {
                for (var col = 0; col < _cols; col++)
                {
                    if (!IsTrace(row, col) || Enumerable.Range(0, 4).Any(side => _sides[row, col, side] == Side.Unknown))
                        continue;

                    var sides = Enumerable.Range(0, 4).Select(side => _sides[row, col, side] == Side.Connected).ToArray();

                    var cost = Shapes.Values.First(shape => shape.Sides.SequenceEqual(sides)).Cost;
                    total += cost * (1 + row + 1000 * col);
                }
            }

            return total;
        }

        private void JoinPaths((int Row, int Col) a, (int Row, int Col) b)
        {
            _connections++;
            var endA = _otherEnd[a.Row, a.Col];
            var endB = _otherEnd[b.Row, b.Col];

            if (endA == b) return;

            _otherEnd[endA.Row, endA.Col] = endB;
            _otherEnd[endB.Row, endB.Col] = endA;

            var isLastConnection = _connections == _traceCount - 1;
            for (var side = 0; side < 4 && !isLastConnection; side++)
                if ((endA.Row + Steps[side].Row, endA.Col + Steps[side].Col) == endB
                    && _sides[endA.Row, endA.Col, side] == Side.Unknown)
                    Set(endA.Row, endA.Col, side, Side.Cut);
        }

        private void SetUnknownSides(int row, int col, Side value)
        {
            for (var side = 0; side < 4; side++)
                if (_sides[row, col, side] == Side.Unknown)
                    Set(row, col, side, value);
        }

        private char Tile(int row, int col) =>
            row >= 0 && row < _rows && col >= 0 && col < _grid[row].Length ? _grid[row][col] : '#';

        private bool IsTrace(int row, int col) => Tile(row, col) != '#';
    }
}
