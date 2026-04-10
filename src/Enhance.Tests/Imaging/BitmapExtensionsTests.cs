using System;
using System.Drawing;
using System.Drawing.Imaging;
using Enhance.Imaging;
using Xunit;

namespace Enhance.Tests.Imaging
{
    public class BitmapExtensionsTests
    {
        private static Bitmap Create24bppBitmap(int width, int height)
        {
            return new Bitmap(width, height, PixelFormat.Format24bppRgb);
        }

        [Fact]
        public void Contrast_ValidRange_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Contrast(0);
            }
        }

        [Fact]
        public void Contrast_MinBoundary_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Contrast(-127);
            }
        }

        [Fact]
        public void Contrast_MaxBoundary_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Contrast(127);
            }
        }

        [Fact]
        public void Contrast_BelowMin_ThrowsArgumentOutOfRange()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => bmp.Contrast(-128));
            }
        }

        [Fact]
        public void Contrast_AboveMax_ThrowsArgumentOutOfRange()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => bmp.Contrast(128));
            }
        }

        [Fact]
        public void Brightness_ValidRange_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Brightness(0);
            }
        }

        [Fact]
        public void Brightness_MinBoundary_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Brightness(-255);
            }
        }

        [Fact]
        public void Brightness_MaxBoundary_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Brightness(255);
            }
        }

        [Fact]
        public void Brightness_BelowMin_ThrowsArgumentOutOfRange()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => bmp.Brightness(-256));
            }
        }

        [Fact]
        public void Brightness_AboveMax_ThrowsArgumentOutOfRange()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => bmp.Brightness(256));
            }
        }

        [Fact]
        public void FixColours_ValidBitmap_DoesNotThrow()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.FixColours();
            }
        }
    }
}
