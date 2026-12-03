using BPCalculator;
using Xunit;

namespace BPCalculator.Tests
{
    public class PulsePressureTests
    {
        [Theory]
        [InlineData(120, 80, 40)]
        [InlineData(110, 70, 40)]
        [InlineData(150, 95, 55)]
        [InlineData(80, 50, 30)]
        [InlineData(190, 100, 90)]
        [InlineData(70, 40, 30)]
        [InlineData(101, 100, 1)]
        public void PulsePressure_ReturnsCorrectDifference(
            int systolic,
            int diastolic,
            int expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            Assert.Equal(expected, bp.PulsePressure);
        }
    }
}