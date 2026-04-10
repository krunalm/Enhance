using System.Linq;
using Enhance.Logic.Models;
using Xunit;

namespace Enhance.Tests.Models
{
    public class ResolutionsTests
    {
        [Fact]
        public void List_Contains20Resolutions()
        {
            Assert.Equal(20, Resolutions.List.Count);
        }

        [Fact]
        public void List_IsSortedAscending()
        {
            var list = Resolutions.List;
            for (int i = 1; i < list.Count; i++)
            {
                Assert.True(list[i].Value > list[i - 1].Value,
                    string.Format("Resolution {0} should be greater than {1}", list[i].Value, list[i - 1].Value));
            }
        }

        [Fact]
        public void AllResolutions_HavePositiveValues()
        {
            foreach (var res in Resolutions.List)
            {
                Assert.True(res.Value > 0);
            }
        }

        [Fact]
        public void AllResolutions_HaveNonEmptyNames()
        {
            foreach (var res in Resolutions.List)
            {
                Assert.False(string.IsNullOrEmpty(res.Name));
            }
        }

        [Fact]
        public void AllResolutions_HaveUniqueValues()
        {
            var list = Resolutions.List;
            var uniqueValues = list.Select(r => r.Value).Distinct().Count();
            Assert.Equal(list.Count, uniqueValues);
        }

        [Fact]
        public void R50_HasValue50()
        {
            Assert.Equal(50, Resolutions.R50.Value);
        }

        [Fact]
        public void R300_HasValue300()
        {
            Assert.Equal(300, Resolutions.R300.Value);
        }

        [Fact]
        public void R9600_HasValue9600()
        {
            Assert.Equal(9600, Resolutions.R9600.Value);
        }

        [Fact]
        public void Resolution_Constructor_SetsProperties()
        {
            var res = new Resolution("Test", 1234);
            Assert.Equal("Test", res.Name);
            Assert.Equal(1234, res.Value);
        }

        [Fact]
        public void List_ReturnsNewInstanceEachCall()
        {
            var list1 = Resolutions.List;
            var list2 = Resolutions.List;
            Assert.NotSame(list1, list2);
        }
    }
}
