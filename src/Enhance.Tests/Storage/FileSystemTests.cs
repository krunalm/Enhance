using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Enhance.Storage;
using Xunit;

namespace Enhance.Tests.Storage
{
    public class FileSystemTests : IDisposable
    {
        private readonly string testDir;

        public FileSystemTests()
        {
            testDir = Path.Combine(Path.GetTempPath(), "Enhance.Tests." + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(testDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }

        [Fact]
        public void GetDrives_ReturnsNonEmpty()
        {
            var drives = FileSystem.GetDrives();
            Assert.NotNull(drives);
            Assert.True(drives.Length > 0);
        }

        [Fact]
        public void GetDirectories_ValidPath_ReturnsArray()
        {
            // Create subdirectories
            Directory.CreateDirectory(Path.Combine(testDir, "sub1"));
            Directory.CreateDirectory(Path.Combine(testDir, "sub2"));

            var dirs = FileSystem.GetDirectories(testDir);
            Assert.NotNull(dirs);
            Assert.Equal(2, dirs.Length);
        }

        [Fact]
        public void GetDirectories_EmptyDirectory_ReturnsEmptyArray()
        {
            var dirs = FileSystem.GetDirectories(testDir);
            Assert.NotNull(dirs);
            Assert.Equal(0, dirs.Length);
        }

        [Fact]
        public void GetDirectories_InvalidPath_ReturnsNull()
        {
            var dirs = FileSystem.GetDirectories(Path.Combine(testDir, "nonexistent"));
            Assert.Null(dirs);
        }

        [Fact]
        public void GetFiles_ValidPath_ReturnsArray()
        {
            File.WriteAllText(Path.Combine(testDir, "test1.txt"), "hello");
            File.WriteAllText(Path.Combine(testDir, "test2.txt"), "world");

            var files = FileSystem.GetFiles(testDir);
            Assert.NotNull(files);
            Assert.Equal(2, files.Length);
        }

        [Fact]
        public void GetFiles_EmptyDirectory_ReturnsEmptyArray()
        {
            var files = FileSystem.GetFiles(testDir);
            Assert.NotNull(files);
            Assert.Equal(0, files.Length);
        }

        [Fact]
        public void GetFiles_InvalidPath_ReturnsNull()
        {
            var files = FileSystem.GetFiles(Path.Combine(testDir, "nonexistent"));
            Assert.Null(files);
        }

        [Fact]
        public void Save_NewFile_CreatesFile()
        {
            var filename = Path.Combine(testDir, "test.bmp");
            using (var bmp = new Bitmap(10, 10))
            {
                FileSystem.Save(bmp, filename);
            }
            Assert.True(File.Exists(filename));
        }

        [Fact]
        public void Save_ExistingFile_OverwritesFile()
        {
            var filename = Path.Combine(testDir, "test.bmp");
            File.WriteAllText(filename, "placeholder");
            var originalSize = new FileInfo(filename).Length;

            using (var bmp = new Bitmap(100, 100))
            {
                FileSystem.Save(bmp, filename);
            }

            Assert.True(File.Exists(filename));
            var newSize = new FileInfo(filename).Length;
            Assert.NotEqual(originalSize, newSize);
        }
    }
}
