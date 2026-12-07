namespace AdventOfCode.Common;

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

    public override string ToString()
    {
        return $"{X},{Y}";
    }
}