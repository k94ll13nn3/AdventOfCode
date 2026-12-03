namespace AdventOfCode.Days;

internal sealed class Day2() : Day("2", "Fulminating Farmland")
{
    public override string ProcessFirst()
    {
        IEnumerable<char> path = GetPath().Skip(1);
        string instructions = Content;
        int steps = 0;

        foreach (char instruction in instructions)
        {
            (int Index, char Item) index = path.Index().First(e => e.Item == instruction);
            steps += index.Index + 1;
            path = path.Skip(index.Index + 1);
        }

        return $"{steps}";
    }

    public override string ProcessSecond()
    {
        IEnumerable<char> path = GetPath().Skip(1);
        string instructions = Content;
        int steps = 0;

        var newInstructions = instructions
            .Select(e => (e, value: Map(e)))
            .OrderBy(e => e.value)
            .Select(e => e.e)
            .ToList();

        foreach (char instruction in newInstructions)
        {
            (int Index, char Item) index = path.Index().First(e => e.Item == instruction);
            steps += index.Index + 1;
            path = path.Skip(index.Index + 1);
        }

        return $"{steps}";

        static int Map(char e)
        {
            return e switch
            {
                'r' => 1,
                'o' => 6,
                'y' => 5,
                'g' => 4,
                'b' => 3,
                'v' => 2,
                _ => -1
            };
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Blocker Bug", "S2190:Loops and recursions should not be infinite", Justification = "Voluntary")]
    private static IEnumerable<char> GetPath()
    {
        while (true)
        {
            yield return 'r';
            yield return 'o';
            yield return 'y';
            yield return 'g';
            yield return 'b';
            yield return 'v';
        }
    }
}
