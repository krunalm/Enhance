using Enhance.Logic.Models;
using Xunit;

namespace Enhance.Tests.Models
{
    public class SupportedValuesTests
    {
        [Theory]
        [InlineData(50, 75)] // the preview resolution, on a scanner that starts at 75 dpi
        [InlineData(75, 75)]
        [InlineData(300, 300)]
        [InlineData(9600, 1200)]
        public void Range_ClampsToLimits(double requested, int expected)
        {
            Assert.Equal(expected, SupportedValues.Range(75, 1200, 1).Nearest(requested));
        }

        [Theory]
        [InlineData(13, 10)]
        [InlineData(16, 18)]
        [InlineData(100, 26)] // 30 is the maximum, but is not a whole number of steps from 10
        public void Range_UsesWholeSteps(double requested, int expected)
        {
            Assert.Equal(expected, SupportedValues.Range(10, 30, 8).Nearest(requested));
        }

        [Fact]
        public void Range_InvalidStep_IsIgnored()
        {
            Assert.Equal(17, SupportedValues.Range(0, 100, 0).Nearest(17));
        }

        [Fact]
        public void Range_MaximumBelowMinimum_ReturnsMinimum()
        {
            Assert.Equal(10, SupportedValues.Range(10, 0, 1).Nearest(5));
        }

        [Theory]
        [InlineData(50, 100)]
        [InlineData(240, 200)]
        [InlineData(300, 300)]
        [InlineData(9600, 600)]
        public void List_ReturnsClosest(double requested, int expected)
        {
            Assert.Equal(expected, SupportedValues.List(new[] { 600, 100, 300, 200 }).Nearest(requested));
        }

        [Fact]
        public void List_Empty_AcceptsAnything()
        {
            Assert.Equal(123, SupportedValues.List(new int[0]).Nearest(123));
        }

        [Fact]
        public void Any_RoundsToWholeNumber()
        {
            Assert.Equal(595, SupportedValues.Any().Nearest(72 * 8.27));
        }
    }
}
