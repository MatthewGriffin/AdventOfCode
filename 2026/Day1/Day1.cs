using _2026.Types;

namespace _2026.Day1
{
    public class Day1
    {
        public static int[] GetTop3CommonNumbers(int[] numbers)
        {
            var groupedNumbers = numbers.GroupBy(number => number)
                                        .Select(group => new GroupedNumber<int> { Value = group.Key, Count = group.Count() })
                                        .OrderByDescending(groupedNumber => groupedNumber.Count).ToArray();
            return [.. groupedNumbers.Take(3)
                                     .Select(groupedNumber => groupedNumber.Value)];
        }

        internal static void PrintDay1Part1Results(int[] numbers)
        {
            Console.WriteLine("Day One Part 1 Results: ");
            var result = 1;
            foreach (var number in Day1.GetTop3CommonNumbers(Day1Data.numbers))
            {
                result *= number;
            }
            Console.WriteLine(result);
        }

        public static int[] GetLeast3CommonNumbers(int[] numbers)
        {
            var groupedNumbers = numbers.GroupBy(number => number)
                                        .Select(group => new GroupedNumber<int> { Value = group.Key, Count = group.Count() })
                                        .OrderBy(groupedNumber => groupedNumber.Count).ToArray();
            return [.. groupedNumbers.Take(3)
                                     .Select(groupedNumber => groupedNumber.Value)];
        }

        internal static void PrintDay1Part2Results(int[] numbers)
        {
            Console.WriteLine("Day One Part 2 Results: ");
            var result = 1;
            foreach (var number in Day1.GetLeast3CommonNumbers(Day1Data.numbers))
            {
                result *= number;
            }
            Console.WriteLine(result);
        }
    }
}
