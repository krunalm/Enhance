using System.Collections.Generic;
using System.Windows.Input;
using Enhance.Models;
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
            Drives = Folder.GetDrives();
        }

        public ICommand BackHomeCommand { get; private set; }

        public IList<Folder> Drives { get; private set; }

        /// <summary>
        /// The image to manage, if any. It belongs to the screen that scanned it.
        /// </summary>
        public EnhanceImage Image { get; private set; }
    }
}
