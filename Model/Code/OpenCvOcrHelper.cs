using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System.Collections.Generic;
using System;
using System.Drawing;
using Tesseract;
using System.Linq;

public class OpenCvOcrHelper
{
    public static List<List<string>> ProcessTable(string imagePath, string t)
    {
        var result = new List<List<string>>();

        Mat src = CvInvoke.Imread(imagePath, ImreadModes.Color);
        Mat gray = new Mat();
        CvInvoke.CvtColor(src, gray, ColorConversion.Bgr2Gray);

        Mat binary = new Mat();
        CvInvoke.AdaptiveThreshold(
            gray, binary, 255,
            AdaptiveThresholdType.GaussianC,
            ThresholdType.BinaryInv,
            15, 10);

        // Detect horizontal lines
    int horizontalSize = Math.Max(5, binary.Width / 30);
        Mat horizontalKernel = CvInvoke.GetStructuringElement(
            ElementShape.Rectangle,
            new Size(horizontalSize, 1),
            new Point(-1, -1));

        Mat horizontal = new Mat();
        CvInvoke.MorphologyEx(binary, horizontal, MorphOp.Open, horizontalKernel, new Point(-1, -1), 1, BorderType.Default, new MCvScalar());
        int verticalSize = Math.Max(5, binary.Height / 30);
        
        // Detect vertical lines
        
        Mat verticalKernel = CvInvoke.GetStructuringElement(
            ElementShape.Rectangle,
            new Size(1, verticalSize),
            new Point(-1, -1));

        Mat vertical = new Mat();
        CvInvoke.MorphologyEx(binary, vertical, MorphOp.Open, verticalKernel, new Point(-1, -1), 1, BorderType.Default, new MCvScalar());

        // Combine lines
        Mat tableMask = new Mat();
        CvInvoke.Add(horizontal, vertical, tableMask);

        // Find contours (cells)
        var contours = new Emgu.CV.Util.VectorOfVectorOfPoint();
        CvInvoke.FindContours(tableMask, contours, null, RetrType.External, ChainApproxMethod.ChainApproxSimple);

        var boxes = new List<Rectangle>();

        for (int i = 0; i < contours.Size; i++)
        {
            var rect = CvInvoke.BoundingRectangle(contours[i]);
            if (rect.Width > 30 && rect.Height > 20)
                boxes.Add(rect);
        }

        // Sort by Y then X
        boxes = boxes
            .OrderBy(r => r.Y)
            .ThenBy(r => r.X)
            .ToList();

        using (var engine = new TesseractEngine(t, "eng", EngineMode.Default))
        {
            int currentY = -1;
            List<string> currentRow = new List<string>();

            foreach (var box in boxes)
            {
                if (currentY == -1)
                    currentY = box.Y;

                if (Math.Abs(box.Y - currentY) > 10)
                {
                    result.Add(currentRow);
                    currentRow = new List<string>();
                    currentY = box.Y;
                }

                using (Mat cell = new Mat(gray, box))
                {
                    Bitmap bmp = cell.ToBitmap();
                    using (var pix = PixConverter.ToPix(bmp))
                    {
                        using (var page = engine.Process(pix))
                        {
                            string text = page.GetText().Trim();
                            currentRow.Add(text);
                        }
                    }
                }
            }

            if (currentRow.Count > 0)
                result.Add(currentRow);
        }

        return result;
    }
}