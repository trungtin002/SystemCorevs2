using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Model.View;
using Model.Dao;
using System.Configuration;
using Model.EF;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Org.BouncyCastle.Asn1.Ocsp;


namespace Model.Code
{
    public class TamCode
    {
		DataAccess db = null;
		public TamCode()
		{
			db = new DataAccess();
		}
		public string CreateNewID(string ID, string Code)
		{
			int numCode = Code.Length;
			int count = Int32.Parse(ID.Remove(0, numCode)) + 1;
			int num0 = ID.Length - numCode - count.ToString().Length;
			string zero0 = "";
			for (int zero = 0; zero < num0; zero++)
			{
				zero0 = zero0 + "0";
			}
			string newID = Code + zero0 + count.ToString();
			return newID;

		}
        public List<ListItemCheck> SearchItem(string searchString)
        {
            List<string> ListSearch = searchString.Split(' ').ToList();
            List<Item> ListID = new List<Item>();
            foreach (var word in ListSearch)
            {
                if (!string.IsNullOrEmpty(word))
                {
                    ListID.AddRange(db.Items.Where(x => x.Name.Contains(word)));
                }
            }
            return ListID.GroupBy(x => x.ID).Select(group => new ListItemCheck { ID = group.Key, Count = group.Count(), Name = group.FirstOrDefault().Name, Img = group.FirstOrDefault().Img, Unit = group.FirstOrDefault().UM }).OrderByDescending(k => k.Count).ToList();
        }

        public bool ResizePDF(string path, int width)
        {
          
            string time = DateTime.Now.ToString("yyMMddHHmmss");
            //string link = path.Split(new string[] { "PDFtemp" }, StringSplitOptions.None)[0] + "PDFSign\\" + time  +".pdf";
            //System.IO.File.Copy(path, link);

            width = 300;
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

            return true;
            //new TAM.Code().ResizePDF(Server.MapPath(path), 300);
        }



    }
}
