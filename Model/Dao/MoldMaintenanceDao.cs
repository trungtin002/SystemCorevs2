using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;


namespace Model.Dao
{
    public class MoldMaintenanceDao
    {
        DataAccess db = null;
        public MoldMaintenanceDao() 
        {
            db= new DataAccess();
        }
        public MoldMaintenance FindId(long? id)
        {
            return db.MoldMaintenances.Find(id);
        }
        public bool Insert(MoldMaintenance mold, string user)
        {
            try
            {
                mold.CreateDate = DateTime.Now;
                mold.CreateBy = user;
                db.MoldMaintenances.Add(mold);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        
        }
        public bool Update(MoldMaintenanceUpdate moldM, string user) 
        {
            try
            {
                var moldMain = FindId(moldM.ID);
                moldMain.DateReceipt = moldM.DateReceipt;
              
                string folder = "~/Data/MoldMaintenance";
                string fileBeforeName = SaveUploadedFile(moldM.TicketFinish, folder);
                if (!string.IsNullOrEmpty(fileBeforeName))
                    moldMain.TicketFinish = $"{folder.Replace("~", "")}/{fileBeforeName}";
                moldMain.ComfirmBy = user;
                moldMain.ComfirmDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch {  return false; }
           
        }
        public IEnumerable<MoldMaintenance> GetAll() 
        { 
            return db.MoldMaintenances.ToList();
        }
        public IEnumerable<MoldMaintenance> GetAllMold(string moldID,int page, int pageSize)
        {
            return db.MoldMaintenances.Where(x=>x.MoldID == moldID).OrderByDescending(x=>x.ID).ToPagedList(page,pageSize);
        }
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder )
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
