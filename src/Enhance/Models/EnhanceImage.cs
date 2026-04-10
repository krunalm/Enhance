using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;
using Phoenix;

namespace Enhance.Models
{
    public class EnhanceImage : ViewModelBase, IDisposable
    {
        private Bitmap bitmap;
        private bool disposed;

        public Bitmap Bitmap
        {
            get { return bitmap; }
            set
            {
                if (bitmap != null && bitmap != value)
                    bitmap.Dispose();
                bitmap = value;
            }
        }

        public BitmapImage Image { get { return ConvertImageToBitmapImage(Bitmap); } }

        public string Filename { get; set; }

        private BitmapImage ConvertImageToBitmapImage(Image source)
        {
            if (source == null) return null;

            var bitmapImage = new BitmapImage();
            using (var ms = new MemoryStream())
            {
                source.Save(ms, ImageFormat.Bmp);
                ms.Position = 0;

                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.StreamSource = ms;
                bitmapImage.EndInit();
            }

            return bitmapImage;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed) return;
            if (disposing && bitmap != null)
            {
                bitmap.Dispose();
                bitmap = null;
            }
            disposed = true;
        }
    }
}
