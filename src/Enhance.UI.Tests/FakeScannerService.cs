using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;

namespace Enhance.UI.Tests
{
    internal class FakeScannerService : IScannerService
    {
        public Func<IList<Scanner>> OnGetScanners = () => new[] { new Scanner("1", "First"), new Scanner("2", "Second") };
        public Func<Bitmap> OnScan = () => new Bitmap(20, 30, PixelFormat.Format24bppRgb);

        public Scanner Scanner;
        public ColorDepth ColorDepth;
        public Resolution Resolution;

        public IList<Scanner> GetScanners()
        {
            return OnGetScanners();
        }

        public Bitmap Scan(Scanner scanner, ColorDepth colorDepth, Resolution resolution,
                           PageSize pageSize = null, Orientation orientation = null)
        {
            Scanner = scanner;
            ColorDepth = colorDepth;
            Resolution = resolution;
            return OnScan();
        }
    }
}
