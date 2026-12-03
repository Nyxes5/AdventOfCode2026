namespace AdventOfCode;

public sealed class Day03 : BaseDay
{
    private readonly string[] _grid;
    private readonly List<(int Row, int Col)> _trees = [];
    private readonly int _rows;
    private readonly int _cols;

    public Day03()
    {
        _grid = [.. File.ReadAllLines(InputFilePath)];
        _rows = _grid.Length;
        _cols = _grid[0].Length;
        
        for (var row = 0; row < _grid.Length; row++)
        {
            for (var col = 0; col < _grid[row].Length; col++)
            {
                if (_grid[row][col] == '#')
                    _trees.Add((row, col));
            }
        }
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private int Solve1()
    {
        var count = 0;

        for (var row = 0; row < _rows - 1; row++)
        {
            for (var col = 0; col < _cols - 1; col++)
            {
                if (!IsTree(row, col))
                    continue;

                for (var size = 1; row + size < _rows && col + size < _cols; size++)
                {
                    if (IsTree(row, col + size) && IsTree(row + size, col) && IsTree(row + size, col + size))
                        count++;
                }
            }
        }

        return count;
    }

    private int Solve2()
    {
        var count = 0;

        foreach (var (row, col) in _trees)
        {
            foreach (var (row2, col2) in _trees)
            {
                // Step from tree A to tree B
                var deltaRow = row2 - row;
                var deltaCol = col2 - col;
                
                // Only count pairs going right so we don't count doubles
                if (deltaCol <= 0 || deltaRow < 0)
                    continue;

                if (IsTree(row + deltaCol, col - deltaRow) && IsTree(row2 + deltaCol, col2 - deltaRow))
                    count++;
            }
        }

        return count;
    }

    private bool IsTree(int row, int col) =>
        row >= 0 && row < _rows && col >= 0 && col < _cols && _grid[row][col] == '#';
}
