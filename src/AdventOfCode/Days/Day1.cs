namespace AdventOfCode.Days;

internal sealed class Day1() : Day("1", "Dusty Shed")
{
    public override string ProcessFirst()
    {
        int result = Lines.Select(int.Parse).GroupBy(id => id).OrderByDescending(g => g.Count()).Take(3).Aggregate(1, (a, b) => a * b.Key);

        return $"{result}";
    }

    public override string ProcessSecond()
    {
        int result = Lines.Select(int.Parse).GroupBy(id => id).OrderBy(g => g.Count()).Take(3).Aggregate(1, (a, b) => a * b.Key);

        return $"{result}";
    }
}
