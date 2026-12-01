using _2026.Day1;

namespace Day1Tests
{
    public class Day1Tests
    {
        [Fact]
        public void CorrectlyGrabsMostCommonTop3Numbers()
        {

            var result = Day1.GetTop3CommonNumbers(Day1TestData.numbers).OrderByDescending(n => n).ToArray();
            Assert.Equal([76, 57, 43], result);
        }

        [Fact]
        public void CorrectlyGrabsLeastCommonTop3Numbers()
        {

            var result = Day1.GetLeast3CommonNumbers(Day1TestData.numbers).OrderByDescending(n => n).ToArray();
            Assert.Equal([588, 212, 525], result);
        }
    }
}
