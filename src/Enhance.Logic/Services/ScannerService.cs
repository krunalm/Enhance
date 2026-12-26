using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Enhance.Logic.Models;
using Enhance.Logic.Services.Interfaces;
using Enhance.Storage;
using WIA;

namespace Enhance.Logic.Services
{
    public class ScannerService : IScannerService
    {
        const string wiaFormatBMP = "{B96B3CAB-0728-11D3-9D7B-0000F81EF32E}";

        /// <summary>
        /// The largest scan to attempt. This is a 32-bit process, so much more than this cannot be loaded.
        /// </summary>
        public const long MaxScanBytes = 512L * 1024 * 1024;

        public IList<Scanner> GetScanners()
        {
            return GetDevices()
                .Where(d => d.Type == WiaDeviceType.ScannerDeviceType)
                .Select(d => new Scanner(d.DeviceID, (string)d.Properties["Description"].get_Value()))
                .ToList();
        }

        public Bitmap Scan(Scanner scanner, ColorDepth colorDepth, Resolution resolution,
                           PageSize pageSize = null, Orientation orientation = null)
        {
            if (scanner == null) throw new ArgumentNullException("scanner");
            if (colorDepth == null) throw new ArgumentNullException("colorDepth");
            if (resolution == null) throw new ArgumentNullException("resolution");

            var device = GetDevices().FirstOrDefault(d => d.DeviceID == scanner.Id);
            if (device == null)
                throw new ScannerException(scanner.Name + " is no longer connected.");

            var items = device.Connect().Items;
            if (items.Count == 0)
                throw new ScannerException(scanner.Name + " has nothing to scan from.");

            var item = items[1];
            Configure(item.Properties, colorDepth, resolution, pageSize, orientation ?? Orientations.Portrait);
            return Transfer(item);
        }

        /// <summary>
        /// The size in memory of an uncompressed bitmap
        /// </summary>
        public static long GetBitmapBytes(int width, int height, int bitsPerPixel)
        {
            // each row is padded to a multiple of 4 bytes
            return ((long)width * bitsPerPixel + 31) / 32 * 4 * height;
        }

        private static IEnumerable<DeviceInfo> GetDevices()
        {
            return new DeviceManager().DeviceInfos.Cast<DeviceInfo>();
        }

        private static void Configure(WIA.Properties properties, ColorDepth colorDepth, Resolution resolution,
                                      PageSize pageSize, Orientation orientation)
        {
            // The intent comes first because setting it makes the driver choose its own values for the rest
            SetNearest(properties, "Current Intent", colorDepth.Value);
            var bitsPerPixel = SetNearest(properties, "Bits Per Pixel", colorDepth.BitsPerPixel);
            var horizontalResolution = SetNearest(properties, "Horizontal Resolution", resolution.Value);
            var verticalResolution = SetNearest(properties, "Vertical Resolution", resolution.Value);

            // The extents are in pixels, so their limits depend on the resolution
            double width, height;
            if (pageSize == null)
            {
                width = properties["Horizontal Extent"].SubTypeMax;
                height = properties["Vertical Extent"].SubTypeMax;
            }
            else
            {
                var isPortrait = orientation.Direction == Orientations.Portrait.Direction;
                width = horizontalResolution * (isPortrait ? pageSize.Width : pageSize.Height);
                height = verticalResolution * (isPortrait ? pageSize.Height : pageSize.Width);
            }

            var bytes = GetBitmapBytes(SetNearest(properties, "Horizontal Extent", width),
                                       SetNearest(properties, "Vertical Extent", height),
                                       bitsPerPixel);
            if (bytes > MaxScanBytes)
                throw new ScannerException("A scan at " + horizontalResolution + " dpi would be too large. Choose a lower resolution.");
        }

        /// <summary>
        /// Sets a property to the closest value that the scanner supports, and returns that value
        /// </summary>
        private static int SetNearest(WIA.Properties properties, string name, double value)
        {
            // Not every scanner has every property
            if (!properties.Exists(name)) return SupportedValues.Any().Nearest(value);

            var property = properties[name];
            if (property.IsReadOnly) return Convert.ToInt32(property.get_Value());

            var nearest = GetSupportedValues(property).Nearest(value);
            property.set_Value(nearest);
            return nearest;
        }

        private static SupportedValues GetSupportedValues(Property property)
        {
            switch (property.SubType)
            {
                case WiaSubType.RangeSubType:
                    return SupportedValues.Range(property.SubTypeMin, property.SubTypeMax, property.SubTypeStep);
                case WiaSubType.ListSubType:
                    return SupportedValues.List(property.SubTypeValues.Cast<object>().Select(Convert.ToInt32));
                default:
                    return SupportedValues.Any();
            }
        }

        private static Bitmap Transfer(Item item)
        {
            // Goes through a file because large scans are too big to also hold as a byte array.
            // Scans can be confidential, so the file must be deleted whatever happens.
            var fileName = Path.Combine(Path.GetTempPath(), "Enhance-" + Guid.NewGuid().ToString("N") + ".bmp");
            try
            {
                var image = (ImageFile)item.Transfer(wiaFormatBMP);
                try
                {
                    image.SaveFile(fileName);
                }
                finally
                {
                    Marshal.ReleaseComObject(image);
                }
                return FileSystem.Load(fileName);
            }
            finally
            {
                File.Delete(fileName);
            }
        }
    }
}
