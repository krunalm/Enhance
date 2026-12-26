using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using AForge.Imaging;
using AForge.Imaging.Filters;
using Image = AForge.Imaging.Image;

namespace Enhance.Imaging
{
    /// <summary>
    /// Extracts, crops, and straightens multiple images in a single scan and returns each as separate bitmaps
    /// </summary>
    public class CropAndStraighten
    {
        /// <summary>
        /// Finds each image on a white background. Returns a copy of the whole bitmap if there are none.
        /// </summary>
        /// <returns>New bitmaps, which the caller must dispose</returns>
        public IList<Bitmap> Apply(Bitmap bitmap)
        {
            var results = new List<Bitmap>();
            try
            {
                using (var inverted = CreateWorkingCopy(bitmap))
                {
                    // assuming scanned background is white we need to invert for the algo to work
                    new Invert().ApplyInPlace(inverted);

                    var blobCounter = new BlobCounter
                    {
                        // set filtering options
                        FilterBlobs = true,
                        MinWidth = 50,
                        MinHeight = 50,
                    };

                    using (var mask = CreateMask(inverted))
                        blobCounter.ProcessImage(mask);

                    foreach (var blob in blobCounter.GetObjectsInformation())
                        results.Add(Extract(blobCounter, inverted, blob));
                }

                if (results.Count == 0)
                    results.Add(Image.Clone(bitmap));

                if (bitmap.HorizontalResolution > 0 && bitmap.VerticalResolution > 0)
                {
                    foreach (var result in results)
                        result.SetResolution(bitmap.HorizontalResolution, bitmap.VerticalResolution);
                }
                return results;
            }
            catch
            {
                foreach (var result in results)
                    result.Dispose();
                throw;
            }
        }

        private static Bitmap CreateMask(Bitmap inverted)
        {
            var mask = CreateGrayscale(inverted);
            new Threshold { ThresholdValue = 25 }.ApplyInPlace(mask);
            new FillHoles().ApplyInPlace(mask);
            return mask;
        }

        private static Bitmap Extract(BlobCounter blobCounter, Bitmap inverted, Blob blob)
        {
            // use inverted source to ensure correct edge colors
            blobCounter.ExtractBlobsImage(inverted, blob, false);

            using (blob.Image)
            using (var blobImage = blob.Image.ToManagedImage())
            {
                using (var straightened = new RotateBilinear(-GetSkewAngle(blobImage)) { FillColor = Color.Black }.Apply(blobImage))
                {
                    var cropped = new ExtractBiggestBlob().Apply(straightened);
                    new Invert().ApplyInPlace(cropped);
                    return cropped;
                }
            }
        }

        private static double GetSkewAngle(Bitmap blobImage)
        {
            using (var grayscale = CreateGrayscale(blobImage))
            {
                var checker = new DocumentSkewChecker();
                var angle = checker.GetSkewAngle(grayscale);

                // It returns -90 when it finds no lines, as for a photo that is already straight
                return Math.Abs(angle) <= checker.MaxSkewToDetect ? angle : 0;
            }
        }

        /// <summary>
        /// Copies the bitmap in a format that all of the filters support: 8bpp grayscale or 24bpp
        /// </summary>
        private static Bitmap CreateWorkingCopy(Bitmap source)
        {
            return Image.IsGrayscale(source) ? Image.Clone(source) : Image.Clone(source, PixelFormat.Format24bppRgb);
        }

        private static Bitmap CreateGrayscale(Bitmap source)
        {
            return Image.IsGrayscale(source) ? Image.Clone(source) : Grayscale.CommonAlgorithms.BT709.Apply(source);
        }
    }
}
