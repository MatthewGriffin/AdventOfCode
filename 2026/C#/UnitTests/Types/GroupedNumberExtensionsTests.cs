using AdventOfCode.Types;

namespace AdventOfCode.Tests.Types
{
    public class GroupedNumberExtensionsTests
    {
        // 9 appears three times; 1-4 each appear twice, listed in reverse so input order can't decide ties.
        private static readonly int[] TiedNumbers = [4, 4, 3, 3, 2, 2, 1, 1, 9, 9, 9];

        [Fact]
        public void MostFrequentBreaksTiesBySmallestValue()
        {
            var result = TiedNumbers.GetNumbersByFrequency(3, Frequency.Most);
            Assert.Equal([9, 1, 2], result);
        }

        [Fact]
        public void LeastFrequentBreaksTiesBySmallestValue()
        {
            var result = TiedNumbers.GetNumbersByFrequency(3, Frequency.Least);
            Assert.Equal([1, 2, 3], result);
        }
    }
}
