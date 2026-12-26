using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Enhance.Storage;

namespace Enhance.Models
{
    /// <summary>
    /// A drive or directory
    /// </summary>
    public class Folder
    {
        // Loaded on demand to avoid enumerating the entire file system
        private readonly Lazy<IList<Folder>> folders;

        public Folder(string name, string path)
        {
            Name = name;
            Path = path;
            folders = new Lazy<IList<Folder>>(LoadFolders);
        }

        public string Name { get; private set; }
        public string Path { get; private set; }

        /// <summary>
        /// The directories within this one, or none if it cannot be read
        /// </summary>
        public IList<Folder> Folders
        {
            get { return folders.Value; }
        }

        public static IList<Folder> GetDrives()
        {
            return FileSystem.GetDrives()
                .Where(d => d.DriveType != DriveType.Network)
                .Select(d => new Folder(d.Name, d.RootDirectory.FullName))
                .ToList();
        }

        private IList<Folder> LoadFolders()
        {
            var directories = FileSystem.GetDirectories(Path) ?? new DirectoryInfo[0];
            return directories.Select(d => new Folder(d.Name, d.FullName)).ToList();
        }
    }
}
