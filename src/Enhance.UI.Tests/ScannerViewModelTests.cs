using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Enhance.Features;
using Enhance.Logic.Models;
using Xunit;

namespace Enhance.UI.Tests
{
    public class ScannerViewModelTests
    {
        private readonly FakeScannerService service = new FakeScannerService();

        private static async Task Scan(ScannerViewModelBase viewModel)
        {
            viewModel.ScanCommand.Execute(null);
            await UiThread.WaitFor(() => !viewModel.IsScanning, "the scan to finish");
        }

        [Fact]
        public void Scan_ShowsImageAndUsesChosenSettings()
        {
            UiThread.Run(async () =>
            {
                var viewModel = new ScanDocumentViewModel(service) { ColorDepth = ColorDepths.Greyscale, Resolution = Resolutions.R600 };
                viewModel.SelectedScanner = viewModel.Scanners[1];
                Assert.False(viewModel.ManageCommand.CanExecute(null));
                Assert.False(viewModel.CopyCommand.CanExecute(null));

                await Scan(viewModel);

                Assert.Equal("2", service.Scanner.Id);
                Assert.Same(ColorDepths.Greyscale, service.ColorDepth);
                Assert.Same(Resolutions.R600, service.Resolution);
                Assert.Equal(20, viewModel.Image.Image.PixelWidth);
                Assert.Null(viewModel.StatusMessage);
                Assert.True(viewModel.ManageCommand.CanExecute(null));
                Assert.True(viewModel.CopyCommand.CanExecute(null));
            });
        }

        [Fact]
        public void DocumentScan_IsBlackAndWhite()
        {
            UiThread.Run(async () =>
            {
                await Scan(new DocScanDocumentViewModel(service));
                Assert.Same(ColorDepths.BlackAndWhite, service.ColorDepth);
                Assert.Same(Resolutions.R300, service.Resolution);
            });
        }

        [Fact]
        public void Commands_AreDisabledWhileScanning()
        {
            UiThread.Run(async () =>
            {
                using (var finish = new ManualResetEvent(false))
                {
                    service.OnScan = () => { finish.WaitOne(); return new Bitmap(5, 5); };
                    var viewModel = new ScanDocumentViewModel(service);

                    viewModel.ScanCommand.Execute(null);
                    Assert.True(viewModel.IsScanning);
                    Assert.Equal("Scanning...", viewModel.StatusMessage);
                    Assert.False(viewModel.ScanCommand.CanExecute(null));
                    Assert.False(viewModel.PreviewCommand.CanExecute(null));

                    finish.Set();
                    await UiThread.WaitFor(() => !viewModel.IsScanning, "the scan to finish");
                    Assert.True(viewModel.ScanCommand.CanExecute(null));
                }
            });
        }

        [Fact]
        public void FailedScan_ShowsMessageKeepsImageAndAllowsRetry()
        {
            UiThread.Run(async () =>
            {
                var viewModel = new ScanDocumentViewModel(service);
                await Scan(viewModel);
                var image = viewModel.Image;

                service.OnScan = () => { throw new COMException("The device is busy"); };
                await Scan(viewModel);

                Assert.Contains("The device is busy", viewModel.StatusMessage);
                Assert.Same(image, viewModel.Image);
                Assert.Equal(20, image.Bitmap.Width);
                Assert.True(viewModel.ScanCommand.CanExecute(null));
            });
        }

        [Fact]
        public void Rescan_ReleasesPreviousScanButNotItsPreview()
        {
            UiThread.Run(async () =>
            {
                var viewModel = new ScanDocumentViewModel(service);
                await Scan(viewModel);
                var first = viewModel.Image;
                await Scan(viewModel);

                Assert.NotSame(first, viewModel.Image);
                Assert.Throws<ArgumentException>(() => first.Bitmap.Width);
                Assert.Equal(20, first.Image.PixelWidth);
            });
        }

        [Fact]
        public void LargeScan_IsShownAtReducedSize()
        {
            UiThread.Run(async () =>
            {
                service.OnScan = () => new Bitmap(4800, 2400);
                var viewModel = new ScanDocumentViewModel(service);
                await Scan(viewModel);

                Assert.Equal(2400, viewModel.Image.Image.PixelWidth);
                Assert.Equal(1200, viewModel.Image.Image.PixelHeight);
                Assert.Equal(4800, viewModel.Image.Bitmap.Width);
            });
        }

        [Fact]
        public void WiaUnavailable_ShowsMessage()
        {
            UiThread.Run(async () =>
            {
                service.OnGetScanners = () => { throw new COMException("Class not registered"); };
                var viewModel = new ScanDocumentViewModel(service);

                Assert.Contains("Class not registered", viewModel.StatusMessage);
                Assert.Empty(viewModel.Scanners);
                Assert.False(viewModel.ScanCommand.CanExecute(null));
                await Task.Yield();
            });
        }

        [Fact]
        public void NoScanners_ShowsMessage()
        {
            UiThread.Run(async () =>
            {
                service.OnGetScanners = () => new Scanner[0];
                Assert.Equal("No scanners were found.", new ScanDocumentViewModel(service).StatusMessage);
                await Task.Yield();
            });
        }
    }
}
