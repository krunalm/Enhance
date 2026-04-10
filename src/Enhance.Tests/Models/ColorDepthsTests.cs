using System.Linq;
using Enhance.Logic.Models;
using Xunit;

namespace Enhance.Tests.Models
{
    public class ColorDepthsTests
    {
        [Fact]
        public void BlackAndWhite_Has1BitPerPixel()
        {
            Assert.Equal(1, ColorDepths.BlackAndWhite.BitsPerPixel);
        }

        [Fact]
        public void Greyscale_Has8BitsPerPixel()
        {
            Assert.Equal(8, ColorDepths.Greyscale.BitsPerPixel);
        }

        [Fact]
        public void Color_Has24BitsPerPixel()
        {
            Assert.Equal(24, ColorDepths.Color.BitsPerPixel);
        }

        [Fact]
        public void List_ContainsAllThreeDepths()
        {
            var list = ColorDepths.List;
            Assert.Equal(3, list.Count);
            Assert.Contains(ColorDepths.BlackAndWhite, list);
            Assert.Contains(ColorDepths.Greyscale, list);
            Assert.Contains(ColorDepths.Color, list);
        }

        [Fact]
        public void List_ReturnsNewInstanceEachCall()
        {
            var list1 = ColorDepths.List;
            var list2 = ColorDepths.List;
            Assert.NotSame(list1, list2);
        }

        [Fact]
        public void AllDepths_HaveUniqueValues()
        {
            var list = ColorDepths.List;
            var uniqueValues = list.Select(d => d.Value).Distinct().Count();
            Assert.Equal(list.Count, uniqueValues);
        }

        [Fact]
        public void AllDepths_HaveNonEmptyNames()
        {
            foreach (var depth in ColorDepths.List)
            {
                Assert.False(string.IsNullOrEmpty(depth.Name));
            }
        }

        [Fact]
        public void ColorDepth_Constructor_SetsAllProperties()
        {
            var depth = new ColorDepth("Test", 42, 16);
            Assert.Equal("Test", depth.Name);
            Assert.Equal(42, depth.Value);
            Assert.Equal(16, depth.BitsPerPixel);
        }
    }
}
