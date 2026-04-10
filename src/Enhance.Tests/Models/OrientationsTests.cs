using System.Linq;
using Enhance.Logic.Models;
using Xunit;

namespace Enhance.Tests.Models
{
    public class OrientationsTests
    {
        [Fact]
        public void List_ContainsTwoOrientations()
        {
            Assert.Equal(2, Orientations.List.Count);
        }

        [Fact]
        public void Portrait_HasDirection0()
        {
            Assert.Equal(0, Orientations.Portrait.Direction);
        }

        [Fact]
        public void Landscape_HasDirection1()
        {
            Assert.Equal(1, Orientations.Landscape.Direction);
        }

        [Fact]
        public void Portrait_HasCorrectName()
        {
            Assert.Equal("Portrait", Orientations.Portrait.Name);
        }

        [Fact]
        public void Landscape_HasCorrectName()
        {
            Assert.Equal("Landscape", Orientations.Landscape.Name);
        }

        [Fact]
        public void AllOrientations_HaveUniqueDirections()
        {
            var list = Orientations.List;
            var uniqueDirections = list.Select(o => o.Direction).Distinct().Count();
            Assert.Equal(list.Count, uniqueDirections);
        }

        [Fact]
        public void Orientation_Constructor_SetsProperties()
        {
            var orientation = new Orientation("Test", 99);
            Assert.Equal("Test", orientation.Name);
            Assert.Equal(99, orientation.Direction);
        }
    }
}
