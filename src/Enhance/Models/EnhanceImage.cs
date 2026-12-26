using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using Enhance.Imaging;

namespace Enhance.Models
{
    /// <summary>
    /// A scanned image, along with a smaller version of it to show on screen
    /// </summary>
    public class EnhanceImage : IDisposable
    {
        // Enough to fill a large display. Full-size scans are slow to draw and use a lot of memory.
        private const int MaxPreviewDimension = 2400;

        /// <summary>
        /// Takes ownership of the bitmap. This is slow for large scans, so avoid calling it on the UI thread.
        /// </summary>
        public EnhanceImage(Bitmap bitmap)
        {
            Bitmap = bitmap;
            try
            {
                using (var preview = bitmap.CreatePreview(MaxPreviewDimension))
                    Image = preview.ToBitmapSource();
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        /// <summary>
        /// The full-size scan. Not usable once this has been disposed.
        /// </summary>
        public Bitmap Bitmap { get; private set; }

        /// <summary>
        /// The version to show on screen, which stays usable after this has been disposed
        /// </summary>
        public BitmapSource Image { get; private set; }

        public void Dispose()
        {
            Bitmap.Dispose();
        }
    }
}
