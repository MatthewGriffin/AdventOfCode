using AdventOfCode.Types;

namespace AdventOfCode.Tests.Day1
{
    public class Day1Tests
    {
        [Fact]
        public void CorrectlyGrabsMostCommonTop3Numbers()
        {
            var result = Day1TestData.Numbers.GetNumbersByFrequency(3, Frequency.Most).OrderByDescending(n => n).ToArray();
            Assert.Equal([76, 57, 43], result);
        }

        [Fact]
        public void CorrectlyGrabsLeastCommonTop3Numbers()
        {
            var result = Day1TestData.Numbers.GetNumbersByFrequency(3, Frequency.Least).OrderByDescending(n => n).ToArray();
            Assert.Equal([78, 55, 45], result);
        }
    }
}
