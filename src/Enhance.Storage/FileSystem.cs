using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security;

namespace Enhance.Storage
{
    public static class FileSystem
    {
        public static DriveInfo[] GetDrives()
        {
            return DriveInfo.GetDrives();
        }

        public static DirectoryInfo[] GetDirectories(string path)
        {
            try
            {
                return new DirectoryInfo(path).GetDirectories();
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (SecurityException)
            {
                return null;
            }
        }

        public static FileInfo[] GetFiles(string path)
        {
            try
            {
                return new DirectoryInfo(path).GetFiles();
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (SecurityException)
            {
                return null;
            }
        }

        /// <summary>
        /// Saves an image in the format given by the file extension. An existing file is only
        /// replaced once the new one has been written in full.
        /// </summary>
        public static void Save(Bitmap image, string filename)
        {
            var format = GetImageFormat(filename);

            // Written next to the target, because a file can only be swapped in on the same volume
            var directory = Path.GetDirectoryName(Path.GetFullPath(filename));
            var temporary = Path.Combine(directory, Path.GetRandomFileName());
            try
            {
                image.Save(temporary, format);

                if (File.Exists(filename))
                    File.Replace(temporary, filename, null);
                else
                    File.Move(temporary, filename);
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        /// <summary>
        /// Loads an image without keeping the file open, preserving its pixel format and resolution
        /// </summary>
        public static Bitmap Load(string filename)
        {
            using (var file = new Bitmap(filename))
            {
                var bounds = new Rectangle(0, 0, file.Width, file.Height);
                var result = new Bitmap(file.Width, file.Height, file.PixelFormat);
                try
                {
                    if ((file.PixelFormat & PixelFormat.Indexed) != 0)
                        result.Palette = file.Palette;
                    if (file.HorizontalResolution > 0 && file.VerticalResolution > 0)
                        result.SetResolution(file.HorizontalResolution, file.VerticalResolution);

                    // Decode straight into the result, so that a large scan is never in memory twice
                    var pixels = result.LockBits(bounds, ImageLockMode.WriteOnly, result.PixelFormat);
                    try
                    {
                        var destination = new BitmapData
                                              {
                                                  Width = pixels.Width,
                                                  Height = pixels.Height,
                                                  Stride = pixels.Stride,
                                                  PixelFormat = pixels.PixelFormat,
                                                  Scan0 = pixels.Scan0
                                              };
                        file.LockBits(bounds, ImageLockMode.ReadOnly | ImageLockMode.UserInputBuffer, file.PixelFormat, destination);
                        file.UnlockBits(destination);
                    }
                    finally
                    {
                        result.UnlockBits(pixels);
                    }
                    return result;
                }
                catch
                {
                    result.Dispose();
                    throw;
                }
            }
        }

        private static ImageFormat GetImageFormat(string filename)
        {
            switch ((Path.GetExtension(filename) ?? string.Empty).ToLowerInvariant())
            {
                case ".bmp":
                    return ImageFormat.Bmp;
                case ".gif":
                    return ImageFormat.Gif;
                case ".jpg":
                case ".jpeg":
                    return ImageFormat.Jpeg;
                case ".png":
                    return ImageFormat.Png;
                case ".tif":
                case ".tiff":
                    return ImageFormat.Tiff;
                default:
                    throw new ArgumentException("Unsupported image file extension: " + filename, "filename");
            }
        }
    }
}
