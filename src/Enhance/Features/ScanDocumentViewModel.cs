using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using Enhance.Imaging;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;
using Phoenix.Commands;

namespace Enhance.Features
{
    public class ScanDocumentViewModel : ScannerViewModelBase
    {
        private readonly DelegateCommand copyCommand;

        public ScanDocumentViewModel(IScannerService scannerService)
            : base(scannerService)
        {
            copyCommand = new DelegateCommand(CopyImage, HasImage);

            ColorDepthsList = ColorDepths.List;
            ColorDepth = ColorDepths.Color;
        }

        public ICommand CopyCommand { get { return copyCommand; } }

        public IList<ColorDepth> ColorDepthsList { get; private set; }
        public ColorDepth ColorDepth { get; set; }

        protected override ColorDepth ScanColorDepth
        {
            get { return ColorDepth; }
        }

        protected override void RaiseCanExecuteChanged()
        {
            base.RaiseCanExecuteChanged();
            copyCommand.RaiseCanExecuteChanged();
        }

        private void CopyImage()
        {
            if (!HasImage()) return;

            try
            {
                Clipboard.SetImage(Image.Bitmap.ToBitmapSource());
                StatusMessage = null;
            }
            catch (Exception ex) when (ex is ExternalException || ex is ImagingException || ex is OutOfMemoryException)
            {
                // Most often because another program is using the clipboard
                StatusMessage = "Could not copy the image: " + ex.Message;
            }
        }
    }
}
