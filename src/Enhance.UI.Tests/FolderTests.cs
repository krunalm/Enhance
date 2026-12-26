using System;
using System.IO;
using System.Linq;
using Enhance.Models;
using Xunit;

namespace Enhance.UI.Tests
{
    public class FolderTests : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "Enhance.UI.Tests." + Guid.NewGuid().ToString("N"));

        public FolderTests()
        {
            Directory.CreateDirectory(Path.Combine(directory, "Parent", "Child"));
        }

        public void Dispose()
        {
            Directory.Delete(directory, true);
        }

        [Fact]
        public void Folders_ListsSubdirectories()
        {
            var parent = Assert.Single(new Folder("Test", directory).Folders);
            Assert.Equal("Parent", parent.Name);
            Assert.Equal("Child", Assert.Single(parent.Folders).Name);
        }

        [Fact]
        public void Folders_UnreadableDirectory_IsEmpty()
        {
            Assert.Empty(new Folder("Missing", Path.Combine(directory, "Missing")).Folders);
        }

        [Fact]
        public void GetDrives_IncludesSystemDrive()
        {
            Assert.Contains(Path.GetPathRoot(Environment.SystemDirectory), Folder.GetDrives().Select(d => d.Path));
        }
    }
}
