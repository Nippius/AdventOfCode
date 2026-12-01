namespace AdventOfCode2026.Day01;

using System.Collections.Generic;

public static class Day01
{
    private static int[] ParseInput(StringReader sr)
    {
        using (sr)
        {
            Dictionary<int, int> idFrequencies = [];
            string? line = sr?.ReadLine();
            while (line is not null)
            {
                if (line != string.Empty)
                {
                    int id = int.Parse(line);
                    if (idFrequencies.TryGetValue(id, out int value))
                    {
                        idFrequencies[id] = ++value;
                    }
                    else
                    {
                        idFrequencies[id] = 1;
                    }
                }
                line = sr?.ReadLine();
            }

            // Can't use SortedDictionary because that only allows sorting the keys against other keys
            // Convert to array
            KeyValuePair<int, int>[] idFrequenciesAsArray = [.. idFrequencies];
            // Sort it
            idFrequenciesAsArray.Sort((x, y) => x.Value - y.Value);

            return [.. idFrequenciesAsArray.Select( x => x.Key)];
        }
    }

    private static long Part1(int[] ids)
    {
        return ids[^1] * ids[^2] *  ids[^3];
    }

    private static long Part2(int[] ids)
    {
        return ids[0] * ids[1] *  ids[2];
    }

    public static void Execute()
    {
        using StringReader? sr = new(File.ReadAllText("./day01/input.txt"));

        int[] input = ParseInput(sr);

        Console.WriteLine($"[AoC 2026 - Day 01 - Part 1] Result: {Part1(input)}");
        Console.WriteLine($"[AoC 2026 - Day 01 - Part 2] Result: {Part2(input)}");
    }
}