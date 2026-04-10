using System;
using System.Drawing;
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

        public static void Save(Bitmap image, string filename)
        {
            if (File.Exists(filename)) File.Delete(filename);

            image.Save(filename);
        }
    }
}
