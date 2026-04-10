using System.Collections.Generic;
using System.IO;
using System.Linq;
using Enhance.Storage;
using Phoenix;

namespace Enhance.Models
{
    public class Root: ViewModelBase
    {
        public Root()
        {
            Drives = new List<Drive>();

            var drives = FileSystem.GetDrives();

            foreach(var drive in drives.Where(x=>x.DriveType != DriveType.Network))
            {
                Drives.Add(new Drive(drive));
            }
        }
        public string Name { get { return "My Computer"; } }
        public List<Drive> Drives { get; set; }
    }

    public class Drive: ViewModelBase
    {
        public Drive(DriveInfo drive)
        {
            Name = drive.Name;
            Path = drive.RootDirectory.FullName;
        }

        public string Name { get; set; }
        public string Path { get; set; }

        // Lazy-load child directories to avoid recursively enumerating the entire file system
        private List<Directory> directories;
        public List<Directory> Directories
        {
            get
            {
                if (directories != null) return directories;

                directories = new List<Directory>();
                var dirInfos = FileSystem.GetDirectories(Path);
                if (dirInfos == null) return directories;

                foreach (var d in dirInfos)
                {
                    if (d != null)
                        directories.Add(new Directory(d));
                }
                return directories;
            }
            set { directories = value; }
        }
    }

    public class Directory: ViewModelBase
    {
        public Directory(DirectoryInfo directory)
        {
            Name = directory.Name;
            Path = directory.FullName;
        }

        public string Name { get; set; }
        public string Path { get; set; }

        // Lazy-load child directories to avoid recursively enumerating the entire file system
        private List<Directory> directories;
        public List<Directory> Directories
        {
            get
            {
                if (directories != null) return directories;

                directories = new List<Directory>();
                var dirInfos = FileSystem.GetDirectories(Path);
                if (dirInfos == null) return directories;

                foreach (var d in dirInfos)
                {
                    if (d != null)
                        directories.Add(new Directory(d));
                }
                return directories;
            }
            set { directories = value; }
        }
    }
}
