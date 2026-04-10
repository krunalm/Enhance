using System.Linq;
using Enhance.Logic.Models;
using Xunit;

namespace Enhance.Tests.Models
{
    public class PageSizesTests
    {
        [Fact]
        public void List_Contains6Sizes()
        {
            Assert.Equal(6, PageSizes.List.Count);
        }

        [Fact]
        public void AllSizes_HavePositiveDimensions()
        {
            foreach (var size in PageSizes.List)
            {
                Assert.True(size.Height > 0, size.Name + " height should be positive");
                Assert.True(size.Width > 0, size.Name + " width should be positive");
            }
        }

        [Fact]
        public void AllSizes_HeightIsGreaterThanWidth()
        {
            // All sizes should have height > width (portrait dimensions in inches)
            foreach (var size in PageSizes.List)
            {
                Assert.True(size.Height > size.Width,
                    string.Format("{0}: height {1} should be > width {2}", size.Name, size.Height, size.Width));
            }
        }

        [Fact]
        public void AllSizes_HaveUniqueNames()
        {
            var list = PageSizes.List;
            var uniqueNames = list.Select(s => s.Name).Distinct().Count();
            Assert.Equal(list.Count, uniqueNames);
        }

        [Fact]
        public void A4_HasCorrectDimensions()
        {
            Assert.Equal(11.69, PageSizes.A4.Height);
            Assert.Equal(8.27, PageSizes.A4.Width);
        }

        [Fact]
        public void Letter_HasCorrectDimensions()
        {
            Assert.Equal(11.0, PageSizes.Letter.Height);
            Assert.Equal(8.5, PageSizes.Letter.Width);
        }

        [Fact]
        public void Legal_HasCorrectDimensions()
        {
            Assert.Equal(14.0, PageSizes.Legal.Height);
            Assert.Equal(8.5, PageSizes.Legal.Width);
        }

        [Fact]
        public void PageSize_Constructor_SetsProperties()
        {
            var size = new PageSize("Custom", 10.0, 5.0);
            Assert.Equal("Custom", size.Name);
            Assert.Equal(10.0, size.Height);
            Assert.Equal(5.0, size.Width);
        }

        [Fact]
        public void ASizes_AreDescendingInArea()
        {
            // A3 > A4 > A5 > A6
            var a3Area = PageSizes.A3.Height * PageSizes.A3.Width;
            var a4Area = PageSizes.A4.Height * PageSizes.A4.Width;
            var a5Area = PageSizes.A5.Height * PageSizes.A5.Width;
            var a6Area = PageSizes.A6.Height * PageSizes.A6.Width;

            Assert.True(a3Area > a4Area);
            Assert.True(a4Area > a5Area);
            Assert.True(a5Area > a6Area);
        }
    }
}
