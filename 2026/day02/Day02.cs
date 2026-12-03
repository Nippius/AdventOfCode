namespace AdventOfCode2026.Day02;

using System.Collections.Generic;

public static class Day02
{
    private static readonly Dictionary<(char srcWaypoint, char dstWaypoint), int> cachedWaypointDistance = new()
    {
        {('r','r'), 6},
        {('r','o'), 1},
        {('r','y'), 2},
        {('r','g'), 3},
        {('r','b'), 4},
        {('r','v'), 5},
        {('o','r'), 5},
        {('o','o'), 6},
        {('o','y'), 1},
        {('o','g'), 2},
        {('o','b'), 3},
        {('o','v'), 4},
        {('y','r'), 4},
        {('y','o'), 5},
        {('y','y'), 6},
        {('y','g'), 1},
        {('y','b'), 2},
        {('y','v'), 3},
        {('g','r'), 3},
        {('g','o'), 4},
        {('g','y'), 5},
        {('g','g'), 6},
        {('g','b'), 1},
        {('g','v'), 2},
        {('b','r'), 2},
        {('b','o'), 3},
        {('b','y'), 4},
        {('b','g'), 5},
        {('b','b'), 6},
        {('b','v'), 1},
        {('v','r'), 1},
        {('v','o'), 2},
        {('v','y'), 3},
        {('v','g'), 4},
        {('v','b'), 5},
        {('v','v'), 6},
    };

    private static char[] ParseInput(StringReader sr)
    {
        using (sr)
        {
            string? line = sr?.ReadLine();

            if (line is not null && line != string.Empty)
            {
                char[] program = new char[line.Length + 1];

                // Make things a bit easier by merging the starting waypoint with the rest of the
                // waypoints since the starting waypoint is always 'r'
                // This makes the code a bit cleaner since we don't need to handle this special case.
                program[0] = 'r';
                // Copy the rest of the waypoints
                Array.Copy(line.ToCharArray(), 0, program, 1, line.Length);

                return program;
            }
        }
        return [];
    }

    private static int Part1(char[] program)
    {
        int distance = 0;
        for (int currentWaypoint = 0; currentWaypoint < program.Length - 1; currentWaypoint++)
        {
            distance += cachedWaypointDistance[(program[currentWaypoint], program[currentWaypoint + 1])];
        }
        return distance;
    }

    private static int Part2(char[] program)
    {
        // Sort the program in place
        for (int currentWaypointIdx = 0; currentWaypointIdx < program.Length - 1; currentWaypointIdx++)
        {
            int replaceMeIdx = currentWaypointIdx + 1;
            int longestDistance = -1;
            int replaceWithMeIdx = -1;
            for (int workingWaypointIdx = replaceMeIdx; workingWaypointIdx < program.Length; workingWaypointIdx++)
            {
                int distance = cachedWaypointDistance[(program[currentWaypointIdx], program[workingWaypointIdx])];

                // We can break early because we know the distance can never be bigger than 6
                if (distance == 6)
                {
                    replaceWithMeIdx = workingWaypointIdx;
                    break;
                }
                else if (distance >= longestDistance)
                {
                    longestDistance = distance;
                    replaceWithMeIdx = workingWaypointIdx;
                }
            }

            (program[replaceMeIdx], program[replaceWithMeIdx]) = (program[replaceWithMeIdx], program[replaceMeIdx]);
        }
        return Part1(program);
    }

    public static void Execute()
    {
        using StringReader? sr = new(File.ReadAllText("./day02/input.txt"));

        char[] input = ParseInput(sr);

        Console.WriteLine($"[AoC 2026 - Day 02 - Part 1] Result: {Part1(input)}");
        Console.WriteLine($"[AoC 2026 - Day 02 - Part 2] Result: {Part2(input)}");
    }
}