namespace AdventOfCode;

public sealed class Day08 : BaseDay
{
    private const long Offset = 100_000_000_000_000;
    private readonly int _length;

    private readonly string _seed;
    private readonly int _start;

    public Day08()
    {
        var values = File.ReadAllLines(InputFilePath)
            .ToDictionary(line => line[..line.IndexOf(':')].Trim(), line => line[(line.IndexOf(':') + 1)..].Trim());
        _seed = values["Seed"];
        _start = int.Parse(values["Password start"]);
        _length = int.Parse(values["Password length"]);
    }

    public override ValueTask<string> Solve_1()
    {
        return new ValueTask<string>(Password(_start));
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>(Password(_start + Offset));
    }

    private string Password(long start)
    {
        var password = "";
        for (var i = 0; i < _length; i++)
            password += CharAt(start - 1 + i);
        return password;
    }

    private char CharAt(long position)
    {
        long seedLength = _seed.Length;
        while (position >= seedLength)
        {
            var step = (long)Math.Sqrt(2.0 * (position - seedLength));
            while (seedLength + step * (step + 1) / 2 <= position) step++;
            while (seedLength + (step - 1) * step / 2 > position) step--;

            var indexInStep = position - (seedLength + (step - 1) * step / 2);
            position = 2 * step - 2 - indexInStep;
        }

        return _seed[(int)position];
    }
}