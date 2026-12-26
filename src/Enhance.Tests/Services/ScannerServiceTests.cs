using System;
using Enhance.Logic.Models;
using Enhance.Logic.Services;
using Xunit;

namespace Enhance.Tests.Services
{
    public class ScannerServiceTests
    {
        [Theory]
        [InlineData(32, 1, 1, 4)]
        [InlineData(33, 1, 1, 8)]
        [InlineData(2481, 3507, 24, 26106108)] // A4 at 300 dpi
        [InlineData(79392, 112224, 24, 26729063424)] // A4 at 9600 dpi
        public void GetBitmapBytes_IncludesRowPadding(int width, int height, int bitsPerPixel, long expected)
        {
            Assert.Equal(expected, ScannerService.GetBitmapBytes(width, height, bitsPerPixel));
        }

        [Fact]
        public void MaxScanBytes_AllowsA4ColorAt1200Dpi()
        {
            Assert.True(ScannerService.GetBitmapBytes(9924, 14028, 24) < ScannerService.MaxScanBytes);
        }

        [Fact]
        public void Scan_MissingArguments_Throws()
        {
            var service = new ScannerService();
            var scanner = new Scanner("id", "name");
            Assert.Throws<ArgumentNullException>(() => service.Scan(null, ColorDepths.Color, Resolutions.R300));
            Assert.Throws<ArgumentNullException>(() => service.Scan(scanner, null, Resolutions.R300));
            Assert.Throws<ArgumentNullException>(() => service.Scan(scanner, ColorDepths.Color, null));
        }
    }
}
