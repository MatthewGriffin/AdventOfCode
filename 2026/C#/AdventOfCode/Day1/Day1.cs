using AdventOfCode.Input;
using AdventOfCode.Types;

namespace AdventOfCode.Day1
{
    public static class Day1
    {
        internal static void PrintDay1Part1Results()
        {
            Console.WriteLine("Day One Part 1 Results: ");
            var numbers = InputReader.ReadNumbers("day1.txt").GetNumbersByFrequency(3, Frequency.Most);
            var result = numbers.Aggregate(1, (total, n) => total * n);
            Console.WriteLine(result);
        }

        internal static void PrintDay1Part2Results()
        {
            Console.WriteLine("Day One Part 2 Results: ");
            var numbers = InputReader.ReadNumbers("day1.txt").GetNumbersByFrequency(3, Frequency.Least);
            var result = numbers.Aggregate(1, (total, n) => total * n);
            Console.WriteLine(result);
        }
    }
}
