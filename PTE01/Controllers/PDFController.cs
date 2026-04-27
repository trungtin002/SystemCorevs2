using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.View;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;


namespace PTE01.Controllers
{
    public class PDFController : BaseController
    {

        public ActionResult ViewPDF(string Path, int? timeout, int zoom = 100)
        {          
            try
            {
                if (!timeout.HasValue)
                {
                    timeout = 0;
                }
                string giaima = Encryptor.DecryptB1(Path);
                var filep = Server.MapPath(giaima);
                Byte[] fileBytes = System.IO.File.ReadAllBytes(filep);
                ViewBag.FileBase = Convert.ToBase64String(fileBytes);
                ViewBag.timeout = timeout.Value;
                ViewBag.zoom = zoom;
                ViewBag.ok = true;
            }
            catch 
            {  ViewBag.ok = false; }
            return View();
        }
        public ActionResult ViewPDFSFTP(string Path,long idftp, int? timeout, int zoom = 100)
        {
            try
            {
                if (!timeout.HasValue)
                {
                    timeout = 0;
                }
                //string giaima = Encryptor.DecryptB1(Path);
                //var filep = Server.MapPath(giaima);
                var file = new SFTPDao().GetFileByte(idftp);
                Byte[] fileBytes = file;
                ViewBag.FileBase = Convert.ToBase64String(fileBytes);
                ViewBag.timeout = timeout.Value;
                ViewBag.zoom = zoom;
                ViewBag.ok = true;
            }
            catch
            { ViewBag.ok = false; }
            return View();
        }
        public ActionResult ViewPDFen(string knil, int zoom = 100)
        {
            var xulychuoi = Encryptor.DecryptB20(knil);
            string Path = xulychuoi.strs;
            string giaima = Encryptor.DecryptB10(Path);
            var filep = Server.MapPath(giaima);
            Byte[] fileBytes = System.IO.File.ReadAllBytes(filep);
            ViewBag.FileBase = Convert.ToBase64String(fileBytes);
            ViewBag.timeout = xulychuoi.ints;
            ViewBag.zoom = zoom;
            return View();
        }
      
    }
}
