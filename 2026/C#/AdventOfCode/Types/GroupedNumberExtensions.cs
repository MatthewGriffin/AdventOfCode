namespace AdventOfCode.Types
{
    public static class GroupedNumberExtensions
    {
        /// <summary>
        /// Returns up to <paramref name="take"/> values, ordered by how often they appear.
        /// Ties are broken by value, smallest first, so the order is always the same.
        /// </summary>
        public static int[] GetNumbersByFrequency(this int[] numbers, int take, Frequency frequency)
        {
            var grouped = numbers.ToGroupedNumbers();

            var ordered = frequency switch
            {
                Frequency.Most => grouped.OrderByDescending(g => g.Count),
                Frequency.Least => grouped.OrderBy(g => g.Count),
                _ => throw new ArgumentOutOfRangeException(nameof(frequency), frequency, null),
            };

            return [.. ordered.ThenBy(g => g.Value)
                              .Take(take)
                              .Select(g => g.Value)];
        }

        internal static GroupedNumber<int>[] ToGroupedNumbers(this int[] numbers)
        {
            return [.. numbers.GroupBy(number => number)
                              .Select(group => new GroupedNumber<int>(group.Key, group.Count()))];
        }
    }
}
