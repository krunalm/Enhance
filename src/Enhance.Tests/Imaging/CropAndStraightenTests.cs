using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using Enhance.Imaging;
using Xunit;

namespace Enhance.Tests.Imaging
{
    public class CropAndStraightenTests
    {
        private static Bitmap CreatePage(PixelFormat format, params Rectangle[] photos)
        {
            var page = new Bitmap(400, 400, format);
            page.SetResolution(300, 300);
            using (var graphics = Graphics.FromImage(page))
            {
                graphics.Clear(Color.White);
                foreach (var photo in photos)
                    graphics.FillRectangle(Brushes.DarkBlue, photo);
            }
            return page;
        }

        private static void Check(Bitmap page, Action<IList<Bitmap>> check)
        {
            using (page)
            {
                var results = new CropAndStraighten().Apply(page);
                try
                {
                    check(results);
                }
                finally
                {
                    foreach (var result in results)
                        result.Dispose();
                }
            }
        }

        [Theory]
        [InlineData(PixelFormat.Format24bppRgb)]
        [InlineData(PixelFormat.Format32bppArgb)]
        [InlineData(PixelFormat.Format32bppRgb)]
        public void Apply_ExtractsEachPhoto(PixelFormat format)
        {
            var page = CreatePage(format, new Rectangle(40, 40, 120, 100), new Rectangle(220, 220, 80, 140));
            Check(page, results =>
            {
                Assert.Equal(new[] { new Size(120, 100), new Size(80, 140) }, results.Select(r => r.Size));
                foreach (var result in results)
                {
                    Assert.Equal(300, result.HorizontalResolution, 0);
                    Assert.Equal(Color.DarkBlue.ToArgb(), result.GetPixel(result.Width / 2, result.Height / 2).ToArgb());
                }
            });
        }

        [Theory]
        [InlineData(10)]
        [InlineData(-10)]
        public void Apply_StraightensSkewedPhoto(float angle)
        {
            var page = CreatePage(PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(page))
            {
                graphics.TranslateTransform(200, 200);
                graphics.RotateTransform(angle);
                graphics.FillRectangle(Brushes.DarkBlue, -100, -60, 200, 120);
            }

            // Left as it is, the photo would take up 218 x 153 pixels
            Check(page, results =>
            {
                var result = Assert.Single(results);
                Assert.InRange(result.Width, 194, 208);
                Assert.InRange(result.Height, 114, 128);
            });
        }

        [Fact]
        public void Apply_IgnoresSpecks()
        {
            var page = CreatePage(PixelFormat.Format24bppRgb, new Rectangle(40, 40, 120, 100), new Rectangle(300, 300, 10, 10));
            Check(page, results => Assert.Single(results));
        }

        [Fact]
        public void Apply_BlankPage_ReturnsCopy()
        {
            var page = CreatePage(PixelFormat.Format24bppRgb);
            Check(page, results =>
            {
                Assert.NotSame(page, Assert.Single(results));
                Assert.Equal(page.Size, results[0].Size);
            });
        }

        [Fact]
        public void Apply_BlackAndWhitePage_IsSupported()
        {
            // New 1bpp bitmaps are entirely black, so the whole page is one photo
            Check(new Bitmap(400, 400, PixelFormat.Format1bppIndexed), results => Assert.Single(results));
        }

        [Fact]
        public void Apply_LeavesOriginalUnchanged()
        {
            var page = CreatePage(PixelFormat.Format24bppRgb, new Rectangle(40, 40, 120, 100));
            Check(page, results =>
            {
                Assert.Equal(Color.White.ToArgb(), page.GetPixel(0, 0).ToArgb());
                Assert.Equal(Color.DarkBlue.ToArgb(), page.GetPixel(100, 90).ToArgb());
            });
        }
    }
}
