using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;

namespace Enhance.Features
{
    public class DocScanDocumentViewModel : ScannerViewModelBase
    {
        public DocScanDocumentViewModel(IScannerService scannerService)
            : base(scannerService)
        {
        }

        protected override ColorDepth ScanColorDepth
        {
            get { return ColorDepths.BlackAndWhite; }
        }
    }
}
