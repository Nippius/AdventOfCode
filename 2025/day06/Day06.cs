namespace AdventOfCode2025.Day06;

using Grid = long[,];

public static class Day06
{
    private static readonly int MAX_GRID_SIZE_X = 4;
    private static readonly int MAX_GRID_SIZE_Y = 1000;

    private class Worksheet(Grid numbers, string[] operations)
    {
        public Grid Numbers { get; private set; } = numbers;
        public string[] Operations { get; private set; } = operations;
    }

    private static Worksheet ParseInput(StringReader sr)
    {
        using (sr)
        {
            Grid numbers = new long[MAX_GRID_SIZE_X, MAX_GRID_SIZE_Y];
            string[] operations = new string[MAX_GRID_SIZE_Y];
            string? line = sr?.ReadLine();

            for (int i = 0; i < MAX_GRID_SIZE_X; i++)
            {
                if (line is not null && line != string.Empty)
                {
                    string[] tempNumbers = line.Split(' ');
                    int insertIdx = 0;
                    for (int j = 0; j < tempNumbers.Length; j++)
                    {
                        if (tempNumbers[j] != string.Empty)
                            numbers[i, insertIdx++] = long.Parse(tempNumbers[j]);
                    }
                }
                line = sr?.ReadLine();
            }

            if (line is not null && line != string.Empty)
            {
                string[] tempOperations = line.Split(' ');
                int insertIdx = 0;
                for (int i = 0; i < tempOperations.Length; i++)
                {
                    if (tempOperations[i] != string.Empty)
                        operations[insertIdx++] = tempOperations[i];
                }
            }

            return new Worksheet(numbers, operations);
        }
    }

    private static int Part1(int sum)
    {
        return sum;
    }

    private static int Part2(int sum)
    {
        return sum;
    }

    public static void Execute()
    {
        int sum = 0;
        using StringReader? sr = new(File.ReadAllText("./day06/input.txt"));

        Worksheet input = ParseInput(sr);

        Console.WriteLine($"[AoC 2025 - Day 06 - Part 1] Result: {Part1(sum)}");
        Console.WriteLine($"[AoC 2025 - Day 06 - Part 2] Result: {Part2(sum)}");
    }
}