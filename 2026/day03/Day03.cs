namespace AdventOfCode2026.Day03;

using Vertice = (int x, int y);

public static class Day03
{
    private static int MAX_X = 0;
    private static int MAX_Y = 0;

    private static List<Vertice> ParseInput(StringReader sr)
    {
        using (sr)
        {
            List<Vertice> vertices = [];
            string? line = sr?.ReadLine();

            while (line is not null)
            {
                if (line != string.Empty)
                {
                    for (MAX_Y = 0; MAX_Y < line.Length; MAX_Y++)
                    {
                        if (line[MAX_Y] == '#')
                        {
                            vertices.Add(new(MAX_X, MAX_Y));
                        }
                    }
                }
                line = sr?.ReadLine();
                MAX_X++;
            }

            return vertices;
        }
    }

    private static int CalculateDistanceCache(List<Vertice> vertices)
    {
        return 0;
    }

    private static int Part1(List<Vertice> vertices)
    {
        List<List<Vertice>> squares = [];
        foreach (Vertice v1 in vertices)
        {

            int distance = 1;
            while (distance < MAX_X)
            {
                Vertice v2 = vertices.Find((v) => { return v.x == v1.x && v.y == v1.y + distance; });
                Vertice v3 = vertices.Find((v) => { return v.x == v1.x + distance && v.y == v1.y + distance; });
                Vertice v4 = vertices.Find((v) => { return v.x == v1.x + distance && v.y == v1.y; });

                if (v2 != default && v3 != default && v4 != default)
                {
                    squares.Add([v1, v2, v3, v4]);
                }
                distance++;
            }
        }

        return squares.Count;
    }

    private static int Part2(List<Vertice> vertices)
    {
        List<List<Vertice>> squares = [];
        foreach (Vertice v1 in vertices)
        {

            
        }

        return squares.Count;
    }

    public static void Execute()
    {

        using StringReader? sr = new(File.ReadAllText("./day03/input.txt"));

        List<Vertice> vertices = ParseInput(sr);

        Console.WriteLine($"[AoC 2026 - Day 03 - Part 1] Result: {Part1(vertices)}");
        Console.WriteLine($"[AoC 2026 - Day 03 - Part 2] Result: {Part2(vertices)}");
    }
}