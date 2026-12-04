namespace AdventOfCode;

public sealed class Day04 : BaseDay
{
    private readonly string[] _barcodes;

    public Day04()
    {
        _barcodes = File.ReadAllLines(InputFilePath).Where(l => l.Length > 0).ToArray();
    }

    public override ValueTask<string> Solve_1() => new(Solve1().ToString());
    public override ValueTask<string> Solve_2() => new(Solve2().ToString());

    private int Solve1() => _barcodes.Sum(MinInstructions);

    private int Solve2() => MinInstructions(string.Concat(_barcodes));

    private static int MinInstructions(string barcode)
    {
        for (var instructionCount = 1; instructionCount < barcode.Length; instructionCount++)
        {
            if (CheckInstructions(barcode, instructionCount))
                return instructionCount;
        }

        return barcode.Length;
    }

    private static bool CheckInstructions(string barcode, int instructionCount)
    {
        for (var instruction = 0; instruction < instructionCount; instruction++)
        {
            char? instructionColor = null;
            for (var i = instruction; i < barcode.Length; i += instructionCount)
            {
                if (barcode[i] == '?') 
                    continue;
                
                if (instructionColor is null)
                {
                    instructionColor = barcode[i];
                }
                else if (instructionColor != barcode[i])
                {
                    return false;
                }
            }
        }

        return true;
    }
}
