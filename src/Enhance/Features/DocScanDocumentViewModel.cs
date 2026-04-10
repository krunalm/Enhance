using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;
using Enhance.Models;
using Phoenix;
using Phoenix.Commands;

namespace Enhance.Features
{
    public class DocScanDocumentViewModel : ViewModelBase
    {
        readonly IScannerService scannerService;

        public DocScanDocumentViewModel(IScannerService scannerService)
        {
            this.scannerService = scannerService;

            FetchScanners();
            BackHomeCommand = new DelegateCommand(NavigateBack);
            ScanCommand = new DelegateCommand(Scan);
            PreviewCommand = new DelegateCommand(Preview);
            ManageCommand = new DelegateCommand(ManageImage);

            SelectedScanner = Scanners.FirstOrDefault();

            ResolutionsList = new ObservableCollection<Resolution>(Resolutions.List);

            Resolution = Resolutions.R300;
        }

        public ObservableCollection<Scanner> Scanners { get; set; }

        public Scanner SelectedScanner { get; set; }

        public EnhanceImage Image { get; set; }

        public bool IsScanning { get; set; }

        public ICommand BackHomeCommand { get; private set; }

        public ICommand ScanCommand { get; private set; }
        public ICommand PreviewCommand { get; private set; }
        public ICommand ManageCommand { get; private set; }

        public Resolution Resolution { get; set; }
        public ObservableCollection<Resolution> ResolutionsList { get; set; }

        private void FetchScanners()
        {
            Scanners = new ObservableCollection<Scanner>(scannerService.GetScanners());
        }

        private void SetImage(Image scannedImage)
        {
            var old = Image;
            Image = new EnhanceImage { Bitmap = new Bitmap(scannedImage) };
            if (old != null) old.Dispose();
        }

        public void Scan()
        {
            if (SelectedScanner == null || IsScanning) return;

            IsScanning = true;
            var device = SelectedScanner.Device;
            var resolution = Resolution;

            Task.Factory.StartNew(() => scannerService.Scan(device, ColorDepths.BlackAndWhite, resolution))
                .ContinueWith(task =>
                {
                    IsScanning = false;
                    if (task.IsFaulted)
                        MessageBox.Show(task.Exception.InnerException.Message);
                    else
                        SetImage(task.Result);
                }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        public void Preview()
        {
            if (SelectedScanner == null || IsScanning) return;

            IsScanning = true;
            var device = SelectedScanner.Device;

            Task.Factory.StartNew(() => scannerService.Scan(device, ColorDepths.BlackAndWhite, Resolutions.R50))
                .ContinueWith(task =>
                {
                    IsScanning = false;
                    if (task.IsFaulted)
                        MessageBox.Show(task.Exception.InnerException.Message);
                    else
                        SetImage(task.Result);
                }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        private void ManageImage()
        {
            if (Image == null) return;

            Controller<HomeController>().InvokeAction(c => c.ManageDocuments(Image));
        }

    }
}
