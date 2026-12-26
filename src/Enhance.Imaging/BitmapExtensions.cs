using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media.Imaging;
using AForge.Imaging;
using AForge.Imaging.Filters;

namespace Enhance.Imaging
{
    ///<summary>
    /// Contains extension methods for System.Drawing.Bitmap classes
    ///</summary>
    public static class BitmapExtensions
    {
        ///<summary>
        /// Copies a System.Drawing.Bitmap to a System.Windows.Media.Imaging.BitmapSource that any thread can use
        ///</summary>
        ///<param name="source">The bitmap to convert</param>
        ///<returns>The converted bitmap</returns>
        public static BitmapSource ToBitmapSource(this System.Drawing.Bitmap source)
        {
            var bitmapHandle = IntPtr.Zero;
            try
            {
                bitmapHandle = source.GetHbitmap();
                var result = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(bitmapHandle, IntPtr.Zero, Int32Rect.Empty,
                                                                                          BitmapSizeOptions.FromEmptyOptions());
                result.Freeze();
                return result;
            }
            catch (ExternalException ex)
            {
                throw new ImagingException("Failed to create BitmapSource", ex);
            }
            finally
            {
                if (bitmapHandle != IntPtr.Zero)
                {
                    NativeMethods.DeleteObject(bitmapHandle);
                }
            }
        }

        /// <summary>
        /// Adjust the contrast of the image
        /// </summary>
        /// <param name="source">the bitmap source</param>
        /// <param name="contrastValue">contrast value in the range of -127 to 127 </param>
        public static void Contrast(this Bitmap source, Int32 contrastValue)
        {
            if (contrastValue < -127 || contrastValue > 127)
                throw new ArgumentOutOfRangeException("contrastValue", "should be between -127 and 127");
            var filter = new ContrastCorrection(contrastValue);
            ApplyInPlace(filter, source);
        }

        /// <summary>
        /// Adjust the brightness of the image
        /// </summary>
        /// <param name="source">the source bitmap</param>
        /// <param name="brightnessValue">brightness adjustment value in the range of -255 to 255</param>
        public static void Brightness(this Bitmap source, Int32 brightnessValue)
        {
            if (brightnessValue < -255 || brightnessValue > 255)
                throw new ArgumentOutOfRangeException("brightnessValue", "should be between -255 and 255");
            var filter = new BrightnessCorrection(brightnessValue);
            ApplyInPlace(filter, source);
        }

        /// <summary>
        /// Restore Colours on a faded image
        /// </summary>
        /// <remarks>
        /// This a simple image enhancement technique tht attempts to restore the original 
        /// colours of a faded image by improving the contrasts of an image
        /// </remarks>
        /// <param name="source">the bitmap that has faded colours</param>
        public static void FixColours(this Bitmap source)
        {
            var filter = new ContrastStretch();
            ApplyInPlace(filter, source);
        }

        /// <summary>
        /// Creates a 24bpp copy that is scaled down, if needed, to fit within the given size
        /// </summary>
        /// <param name="source">the bitmap to copy</param>
        /// <param name="maxDimension">the longest allowed width or height, in pixels</param>
        public static Bitmap CreatePreview(this Bitmap source, int maxDimension)
        {
            if (maxDimension < 1)
                throw new ArgumentOutOfRangeException("maxDimension", "should be at least 1");

            var scale = Math.Min(1.0, (double)maxDimension / Math.Max(source.Width, source.Height));
            var width = Math.Max(1, (int)Math.Round(source.Width * scale));
            var height = Math.Max(1, (int)Math.Round(source.Height * scale));

            var preview = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            try
            {
                using (var graphics = Graphics.FromImage(preview))
                using (var attributes = new ImageAttributes())
                {
                    // Without this the edges are blended with the empty area outside the image
                    attributes.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.Clear(Color.White);
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.DrawImage(source, new Rectangle(0, 0, width, height),
                                       0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
                }
                return preview;
            }
            catch
            {
                preview.Dispose();
                throw;
            }
        }

        private static void ApplyInPlace(IInPlaceFilter filter, Bitmap source)
        {
            try
            {
                filter.ApplyInPlace(source);
            }
            catch (UnsupportedImageFormatException ex)
            {
                throw new ImagingException("This adjustment does not support " + source.PixelFormat + " images", ex);
            }
        }
    }
}
