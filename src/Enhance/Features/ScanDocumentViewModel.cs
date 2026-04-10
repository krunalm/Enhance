using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;
using Enhance.Models;
using Phoenix;
using Phoenix.Commands;

namespace Enhance.Features
{
    public class ScanDocumentViewModel : ViewModelBase
    {
        [DllImport("gdi32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool DeleteObject(IntPtr hObject);

        readonly IScannerService scannerService;

        public ScanDocumentViewModel(IScannerService scannerService)
        {
            this.scannerService = scannerService;

            FetchScanners();
            BackHomeCommand = new DelegateCommand(NavigateBack);
            ScanCommand = new DelegateCommand(Scan);
            PreviewCommand = new DelegateCommand(Preview);
            CopyCommand = new DelegateCommand(CopyImage);
            ManageCommand = new DelegateCommand(ManageImage);

            SelectedScanner = Scanners.FirstOrDefault();

            ColorDepthsList = new ObservableCollection<ColorDepth>(ColorDepths.List);
            ResolutionsList = new ObservableCollection<Resolution>(Resolutions.List);

            ColorDepth = ColorDepths.Color;
            Resolution = Resolutions.R300;
        }

        public ObservableCollection<Scanner> Scanners { get; set; }

        public Scanner SelectedScanner { get; set; }

        public EnhanceImage Image { get; set; }

        public bool IsScanning { get; set; }

        public ICommand BackHomeCommand { get; private set; }

        public ICommand ScanCommand { get; private set; }
        public ICommand PreviewCommand { get; private set; }
        public ICommand CopyCommand { get; private set; }
        public ICommand ManageCommand { get; private set; }

        public ColorDepth ColorDepth { get; set; }
        public ObservableCollection<ColorDepth> ColorDepthsList { get; set; }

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
            var colorDepth = ColorDepth;
            var resolution = Resolution;

            Task.Factory.StartNew(() => scannerService.Scan(device, colorDepth, resolution))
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
            var colorDepth = ColorDepth;

            Task.Factory.StartNew(() => scannerService.Scan(device, colorDepth, Resolutions.R50))
                .ContinueWith(task =>
                {
                    IsScanning = false;
                    if (task.IsFaulted)
                        MessageBox.Show(task.Exception.InnerException.Message);
                    else
                        SetImage(task.Result);
                }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        private void CopyImage()
        {
            if (Image == null) return;

            // GetHbitmap() creates a GDI handle that must be released via DeleteObject
            IntPtr hBitmap = Image.Bitmap.GetHbitmap();
            try
            {
                var bs = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                Clipboard.SetImage(bs);
            }
            finally
            {
                DeleteObject(hBitmap);
            }
        }

        private void ManageImage()
        {
            if (Image == null) return;

            Controller<HomeController>().InvokeAction(c => c.ManageDocuments(Image));
        }

    }
}
