using iTextSharp.text;
using iTextSharp.text.pdf;
using Model.Code;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;


namespace PTE01.Controllers
{
    public class BaseTool : BaseController
    {
        public bool ResizeimgRename(string file)
        {
            string path = file;
            System.Drawing.Image img = System.Drawing.Image.FromFile(string.Concat(path));
            var check = path.Split(new string[] { "files\\" }, StringSplitOptions.None);
            var newfile = check[0] + "files\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + check[1];
            var H = 300 * img.Height / img.Width;
            var imgnew = (new Bitmap(img, new Size(300, H)));
            imgnew.Save(newfile);
            img.Dispose();
            System.IO.File.Delete(path);
            return true;
        }
        //public bool Resizeimg(string path)        {
        //    System.Drawing.Image img = System.Drawing.Image.FromFile(string.Concat(path));
        //    var H = 300 * img.Height / img.Width;
        //    var imgnew = (new Bitmap(img, new Size(300, H)));
        //    img.Dispose();
        //    imgnew.Save(path);
        //    return true;
        //}
        public bool ResizeImg(string path, int width)
        {
            System.Drawing.Image img = System.Drawing.Image.FromFile(string.Concat(path));
            double ratioX = width / (double)img.Width;
            int newHeight = Convert.ToInt32(img.Height * ratioX);
            var destRect = new System.Drawing.Rectangle(0, 0, width, newHeight);
            var output = new Bitmap(width, newHeight);
            output.SetResolution(img.HorizontalResolution, img.VerticalResolution);
            using (var gr = Graphics.FromImage(output))
            {
                gr.CompositingMode = CompositingMode.SourceCopy;
                gr.CompositingQuality = CompositingQuality.HighQuality;
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    gr.DrawImage(img, destRect, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, wrapMode);
                }

            }
            img.Dispose();
            //System.IO.File.Delete(path);    
            output.Save(path, ImageFormat.Jpeg);
            return true;
        }
        public bool Resizeimg2(string path, int width)
        {
            width = 300;
            System.Drawing.Image img = System.Drawing.Image.FromFile(path);
            double ratioX = 300 / (double)img.Width;
            int newHeight = Convert.ToInt32(img.Height * ratioX);
            Bitmap resizedImg = new Bitmap(width, newHeight, System.Drawing.Imaging.PixelFormat.Format16bppRgb555);
            using (Graphics g = Graphics.FromImage(resizedImg))
            {
                g.DrawImage(img, 0, 0, width, newHeight);
            }
            img.Dispose();
            resizedImg.Save(path);
            return true;
        }
       
        public string ResizePDF(string path, int width)
        {

            string time = DateTime.Now.ToString("yyMMddHHmmss");

            string outPDF = path.Split(new string[] { "PDFtemp" }, StringSplitOptions.None)[0] + "PDFSign\\" + time + ".pdf";
            PdfReader pdfr = new PdfReader(path);
            var pdfW = pdfr.GetPageSize(1).Width;
            var scale = width / pdfW;
            iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4);
            iTextSharp.text.Document.Compress = true;

            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outPDF, FileMode.Create));
            doc.Open();

            PdfContentByte cb = writer.DirectContent;
            PdfImportedPage page;

            for (int i = 1; i < pdfr.NumberOfPages + 1; i++)
            {
                page = writer.GetImportedPage(pdfr, i);
                cb.AddTemplate(page, scale, 0, 0, scale, 0, 0);
                doc.NewPage();
            }

            doc.Close();
            pdfr.Dispose();

            //just renaming, conversion / resize process ends at doc.close() above
            //System.IO.File.Delete(@"D:\Coding\Code\System\etpsystem\PTE01\App_Data\uploads\PDF\20230812101248BOMN Document.pdf");
            System.IO.File.Copy(outPDF, path, true);

            return outPDF;
            //new TAM.Code().ResizePDF(Server.MapPath(path), 300);
        }
        //public bool ResizePDF(string path, int width)
        //{
        //    //path = @"D:\Coding\Code\System\etpsystem\PTE01\App_Data\uploads\PDF\20230812101248BOMN Document.pdf";
        //    width = 300;
        //    string outPDF = @"D:\Coding\Code\System\etpsystem\PTE01\App_Data\uploads\PDF\temp.pdf";
        //    PdfReader pdfr = new PdfReader(path);
        //    float scale = width / pdfr.GetPageSize(1).Width;
        //    var pgSize = new iTextSharp.text.Rectangle(width, scale * pdfr.GetPageSize(1).Height);
        //    iTextSharp.text.Document doc = new iTextSharp.text.Document(pgSize);
        //    iTextSharp.text.Document.Compress = true;
        //    PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outPDF, FileMode.Create));
        //    doc.Open();
        //    PdfContentByte cb = writer.DirectContent;
        //    PdfImportedPage page;
        //    for (int i = 1; i < pdfr.NumberOfPages + 1; i++)
        //    {
        //        page = writer.GetImportedPage(pdfr, i);
        //        cb.AddTemplate(page, scale, 0, 0, scale, 0, 0);
        //        doc.NewPage();
        //    }
        //    doc.Close();
        //    pdfr.Dispose();

        //    //just renaming, conversion / resize process ends at doc.close() above
        //    //System.IO.File.Delete(@"D:\Coding\Code\System\etpsystem\PTE01\App_Data\uploads\PDF\20230812101248BOMN Document.pdf");
        //    System.IO.File.Copy(outPDF, path, true);

        //    return true;
        //}
    }
}
