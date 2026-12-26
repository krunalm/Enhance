using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;
using Enhance.Models;
using Phoenix;
using Phoenix.Commands;

namespace Enhance.Features
{
    /// <summary>
    /// The behaviour shared by the screens that scan
    /// </summary>
    public abstract class ScannerViewModelBase : ViewModelBase
    {
        private readonly IScannerService scannerService;
        private readonly DelegateCommand scanCommand;
        private readonly DelegateCommand previewCommand;
        private readonly DelegateCommand manageCommand;

        private Scanner selectedScanner;
        private EnhanceImage image;
        private bool isScanning;
        private string statusMessage;
        private bool isClosed;

        protected ScannerViewModelBase(IScannerService scannerService)
        {
            this.scannerService = scannerService;

            BackHomeCommand = new DelegateCommand(GoBack);
            scanCommand = new DelegateCommand(() => Scan(Resolution), CanScan);
            previewCommand = new DelegateCommand(() => Scan(Resolutions.R50), CanScan);
            manageCommand = new DelegateCommand(ManageImage, HasImage);

            ResolutionsList = Resolutions.List;
            Resolution = Resolutions.R300;

            Scanners = GetScanners();
            selectedScanner = Scanners.FirstOrDefault();
        }

        public ICommand BackHomeCommand { get; private set; }
        public ICommand ScanCommand { get { return scanCommand; } }
        public ICommand PreviewCommand { get { return previewCommand; } }
        public ICommand ManageCommand { get { return manageCommand; } }

        public IList<Scanner> Scanners { get; private set; }

        public IList<Resolution> ResolutionsList { get; private set; }
        public Resolution Resolution { get; set; }

        public Scanner SelectedScanner
        {
            get { return selectedScanner; }
            set
            {
                selectedScanner = value;
                OnPropertyChanged("SelectedScanner");
                RaiseCanExecuteChanged();
            }
        }

        public EnhanceImage Image
        {
            get { return image; }
            private set
            {
                image = value;
                OnPropertyChanged("Image");
                RaiseCanExecuteChanged();
            }
        }

        public bool IsScanning
        {
            get { return isScanning; }
            private set
            {
                isScanning = value;
                OnPropertyChanged("IsScanning");
                RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// What is happening or what went wrong, or null if there is nothing to say
        /// </summary>
        public string StatusMessage
        {
            get { return statusMessage; }
            protected set
            {
                statusMessage = value;
                OnPropertyChanged("StatusMessage");
            }
        }

        protected abstract ColorDepth ScanColorDepth { get; }

        protected bool HasImage()
        {
            return Image != null;
        }

        protected virtual void RaiseCanExecuteChanged()
        {
            scanCommand.RaiseCanExecuteChanged();
            previewCommand.RaiseCanExecuteChanged();
            manageCommand.RaiseCanExecuteChanged();
        }

        private IList<Scanner> GetScanners()
        {
            try
            {
                var scanners = scannerService.GetScanners();
                if (scanners.Count == 0)
                    statusMessage = "No scanners were found.";
                return scanners;
            }
            catch (COMException ex)
            {
                statusMessage = "Could not look for scanners: " + ex.Message;
                return new List<Scanner>();
            }
        }

        private bool CanScan()
        {
            return SelectedScanner != null && !IsScanning;
        }

        private async void Scan(Resolution resolution)
        {
            if (!CanScan()) return;

            var scanner = SelectedScanner;
            var colorDepth = ScanColorDepth;

            IsScanning = true;
            StatusMessage = "Scanning...";
            try
            {
                var scanned = await Task.Run(() => new EnhanceImage(scannerService.Scan(scanner, colorDepth, resolution)));
                if (isClosed)
                {
                    scanned.Dispose();
                    return;
                }

                var old = Image;
                Image = scanned;
                if (old != null) old.Dispose();
                StatusMessage = null;
            }
            catch (Exception ex)
            {
                StatusMessage = "Could not scan: " + ex.Message;
            }
            finally
            {
                IsScanning = false;
            }
        }

        private void GoBack()
        {
            // This screen cannot be returned to, so release the full-size scan now
            isClosed = true;
            NavigateBack();
            if (Image != null) Image.Dispose();
        }

        private void ManageImage()
        {
            if (!HasImage()) return;

            Controller<HomeController>().InvokeAction(c => c.ManageDocuments(Image));
        }
    }
}
