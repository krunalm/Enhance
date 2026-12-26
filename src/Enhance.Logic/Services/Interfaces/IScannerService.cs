using System.Collections.Generic;
using System.Drawing;
using Enhance.Logic.Models;

namespace Enhance.Logic.Services.Interfaces
{
    public interface IScannerService
    {
        IList<Scanner> GetScanners();

        /// <summary>
        /// Scans a page, using the nearest settings that the scanner supports
        /// </summary>
        /// <param name="pageSize">the area to scan, or null for everything the scanner can reach</param>
        /// <param name="orientation">how the page is placed, or null for portrait</param>
        /// <returns>A new bitmap, which the caller must dispose</returns>
        Bitmap Scan(Scanner scanner, ColorDepth colorDepth, Resolution resolution,
                    PageSize pageSize = null, Orientation orientation = null);
    }
}
