using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using Enhance.Models;
using Enhance.Storage;
using Phoenix;
using Phoenix.Commands;

namespace Enhance.Features
{
    public class ManageDocumentsViewModel : ViewModelBase
    {
        public ManageDocumentsViewModel(EnhanceImage image)
        {
            BackHomeCommand = new DelegateCommand(NavigateBack);
            Image = image;

            Directories = new Root();
        }

        public ICommand BackHomeCommand { get; private set; }

        public Root Directories { get; set; }
        //public ObservableCollection<FileSystemInfo> Directories { get; set; }

        public ObservableCollection<FileInfo> Files { get; set; }
        public FileInfo SelectedFile { get; set; }

        public EnhanceImage Image { get; set; }
    }
}