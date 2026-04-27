using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Model.Dao
{
    public class MoldRepairDao
    {
        DataAccess db = null;
        public MoldRepairDao()
        {
            db = new DataAccess();
        }
        public MoldRepair Find(long id)
        {
            return db.MoldRepairs.Find(id);
        }
        public bool Update(MoldRepair repair, string user, HttpPostedFileBase fileRepair) 
        {
            var model = Find(repair.ID);
            model.ComfirmBy = user;
            model.ComfirmDate = DateTime.Now;
            model.DateReceipt = repair.DateReceipt;
            string folder = "~/Data/MoldRepair";

            string fileBeforeName = SaveUploadedFile(fileRepair, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                model.TicketFinish = $"{folder.Replace("~", "")}/{fileBeforeName}";
            db.SaveChanges();
            return true;
        }
        public bool Insert(MoldRepair entity, string user, HttpPostedFileBase fileBase) 
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            string folder = "~/Data/MoldRepair";

            string fileBeforeName = SaveUploadedFile(fileBase, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                entity.TicketRequire = $"{folder.Replace("~", "")}/{fileBeforeName}";
            db.MoldRepairs.Add(entity);
            db.SaveChanges();
            return true;
        }
        public IEnumerable<MoldRepair> GetAll()
        {
            return db.MoldRepairs.ToList();
        }
        public IEnumerable<MoldRepair> GetAllRepair(string moldID,int page, int pageSize) 
        {
            return db.MoldRepairs.Where(x=>x.MoldID == moldID).OrderByDescending(x=>x.ID).ToPagedList(page,pageSize);
        }
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/MoldMaintenance")
        {
            if (file == null || file.ContentLength == 0)
                return null;
            string originalFileName = Path.GetFileName(file.FileName);
            string extension = Path.GetExtension(originalFileName);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");
            string safeFileName = cleanName + extension;
            string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
            string fullPath = Path.Combine(folderPath, safeFileName);
            file.SaveAs(fullPath);
            return safeFileName;
        }
    }
}
