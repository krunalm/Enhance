using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;
using Phoenix;

namespace Enhance.Models
{
    public class EnhanceImage: ViewModelBase
    {
        public Bitmap Bitmap { get; set; }
        public BitmapImage Image { get { return ConvertImageToBitmapImage(Bitmap); } }

        public string Filename { get; set; }

        private BitmapImage ConvertImageToBitmapImage(Image bitmap)
        {
            if (bitmap == null) return null;

            var bitmapImage = new BitmapImage();
            // Use MemoryStream to avoid temp file leaks and FileStream disposal issues
            using (var ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Bmp);
                ms.Position = 0;

                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.StreamSource = ms;
                bitmapImage.EndInit();
            }

            return bitmapImage;
        }
    }
}
