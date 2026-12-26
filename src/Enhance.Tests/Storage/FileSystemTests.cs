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
            Assert.Empty(dirs);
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
            Assert.Empty(files);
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

        [Theory]
        [InlineData("test.bmp", "42-4D")]
        [InlineData("test.gif", "47-49")]
        [InlineData("test.jpg", "FF-D8")]
        [InlineData("test.JPEG", "FF-D8")]
        [InlineData("test.png", "89-50")]
        [InlineData("test.tif", "4")]
        public void Save_UsesFormatFromExtension(string name, string expectedStart)
        {
            var filename = Path.Combine(testDir, name);
            using (var bmp = new Bitmap(10, 10))
            {
                FileSystem.Save(bmp, filename);
            }
            Assert.StartsWith(expectedStart, BitConverter.ToString(File.ReadAllBytes(filename)));
            Assert.Single(Directory.GetFiles(testDir));
        }

        [Fact]
        public void Save_UnknownExtension_ThrowsAndKeepsExistingFile()
        {
            var filename = Path.Combine(testDir, "test.xyz");
            File.WriteAllText(filename, "original");
            using (var bmp = new Bitmap(10, 10))
            {
                Assert.Throws<ArgumentException>(() => FileSystem.Save(bmp, filename));
            }
            Assert.Equal("original", File.ReadAllText(filename));
        }

        [Fact]
        public void Save_WhenWritingFails_KeepsExistingFileAndLeavesNothingBehind()
        {
            var filename = Path.Combine(testDir, "test.png");
            File.WriteAllText(filename, "original");
            var disposed = new Bitmap(10, 10);
            disposed.Dispose();

            Assert.ThrowsAny<Exception>(() => FileSystem.Save(disposed, filename));

            Assert.Equal("original", File.ReadAllText(filename));
            Assert.Single(Directory.GetFiles(testDir));
        }

        [Fact]
        public void Load_PreservesPixelsAndResolution()
        {
            var filename = Path.Combine(testDir, "test.bmp");
            using (var bmp = new Bitmap(33, 20, PixelFormat.Format24bppRgb))
            {
                bmp.SetResolution(300, 300);
                bmp.SetPixel(0, 0, Color.Red);
                bmp.SetPixel(32, 19, Color.Blue);
                FileSystem.Save(bmp, filename);
            }

            using (var loaded = FileSystem.Load(filename))
            {
                Assert.Equal(new Size(33, 20), loaded.Size);
                Assert.Equal(PixelFormat.Format24bppRgb, loaded.PixelFormat);
                Assert.Equal(300, loaded.HorizontalResolution, 0);
                Assert.Equal(Color.Red.ToArgb(), loaded.GetPixel(0, 0).ToArgb());
                Assert.Equal(Color.Blue.ToArgb(), loaded.GetPixel(32, 19).ToArgb());
                Assert.Equal(Color.Black.ToArgb(), loaded.GetPixel(10, 10).ToArgb());

                // The file must not be left locked
                File.Delete(filename);
                Assert.False(File.Exists(filename));
            }
        }

        [Fact]
        public void Load_BlackAndWhite_StaysAt1BitPerPixel()
        {
            var filename = Path.Combine(testDir, "test.bmp");
            File.WriteAllBytes(filename, CreateBlackAndWhiteBmp());

            using (var loaded = FileSystem.Load(filename))
            {
                Assert.Equal(PixelFormat.Format1bppIndexed, loaded.PixelFormat);
                Assert.Equal(Color.White.ToArgb(), loaded.GetPixel(0, 0).ToArgb());
                Assert.Equal(Color.Black.ToArgb(), loaded.GetPixel(1, 0).ToArgb());
                Assert.Equal(Color.Black.ToArgb(), loaded.GetPixel(0, 1).ToArgb());
                Assert.Equal(Color.White.ToArgb(), loaded.GetPixel(1, 1).ToArgb());
            }
        }

        /// <summary>
        /// A 2x2 checkerboard, with white at the top left
        /// </summary>
        private static byte[] CreateBlackAndWhiteBmp()
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(new[] { 'B', 'M' });
                writer.Write(70); // file size
                writer.Write(0);
                writer.Write(62); // offset of the pixels
                writer.Write(40); // header size
                writer.Write(2); // width
                writer.Write(2); // height
                writer.Write((short)1); // planes
                writer.Write((short)1); // bits per pixel
                writer.Write(0); // compression
                writer.Write(8); // size of the pixels
                writer.Write(11811); // 300 dpi, in pixels per metre
                writer.Write(11811);
                writer.Write(2); // colours
                writer.Write(2);
                writer.Write(0x00000000); // black
                writer.Write(0x00FFFFFF); // white
                writer.Write(0x40); // bottom row: black, white
                writer.Write(0x80); // top row: white, black
                return stream.ToArray();
            }
        }
    }
}
