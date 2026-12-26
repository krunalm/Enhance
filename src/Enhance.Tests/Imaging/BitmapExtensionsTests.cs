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

        [Fact]
        public void Brightness_ChangesPixels()
        {
            using (var bmp = Create24bppBitmap(10, 10))
            {
                bmp.Brightness(255);
                Assert.Equal(Color.White.ToArgb(), bmp.GetPixel(5, 5).ToArgb());
            }
        }

        [Fact]
        public void Adjustments_BlackAndWhiteBitmap_ThrowImagingException()
        {
            using (var bmp = new Bitmap(10, 10, PixelFormat.Format1bppIndexed))
            {
                Assert.Throws<ImagingException>(() => bmp.Contrast(10));
                Assert.Throws<ImagingException>(() => bmp.Brightness(10));
                Assert.Throws<ImagingException>(() => bmp.FixColours());
            }
        }

        [Theory]
        [InlineData(400, 200, 100, 100, 50)]
        [InlineData(200, 400, 100, 50, 100)]
        [InlineData(60, 30, 100, 60, 30)]
        [InlineData(5000, 1, 100, 100, 1)]
        public void CreatePreview_FitsWithinLimit(int width, int height, int limit, int expectedWidth, int expectedHeight)
        {
            using (var bmp = Create24bppBitmap(width, height))
            using (var preview = bmp.CreatePreview(limit))
            {
                Assert.Equal(new Size(expectedWidth, expectedHeight), preview.Size);
            }
        }

        [Fact]
        public void CreatePreview_KeepsColoursUpToTheEdges()
        {
            using (var bmp = Create24bppBitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(bmp))
                    graphics.Clear(Color.Red);

                using (var preview = bmp.CreatePreview(50))
                {
                    foreach (var edge in new[] { preview.GetPixel(0, 0), preview.GetPixel(49, 49) })
                    {
                        // Scaling can round slightly
                        Assert.InRange(edge.R, 250, 255);
                        Assert.InRange(edge.G, 0, 5);
                        Assert.InRange(edge.B, 0, 5);
                    }
                }
            }
        }
    }
}
