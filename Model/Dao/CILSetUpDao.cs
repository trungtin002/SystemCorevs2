using Model.EF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Model.Dao
{
    public class CILSetUpDao
    {
        DataAccess db = null;
        public CILSetUpDao() 
        {
            db = new DataAccess();
        }
        public CILSetUp FindId(long id)
        {
            return db.CILSetUps.Find(id);
        }
        public bool Delete(long id)
        {
            try
            {
                var device = db.CILSetUps.FirstOrDefault(x => x.ID == id);
                device.IsActive = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex) { return false; }
            
        }
        public bool Edit(long id, CILSetUp model, HttpPostedFileBase fileOPL,string user) 
        {
            try
            {
                var setUp = db.CILSetUps.FirstOrDefault(x => x.ID == id);
                setUp.CILPoint = model.CILPoint;
                setUp.IsStatus = model.IsStatus;
                setUp.InsStandard = model.InsStandard;
                setUp.InsItem = model.InsItem;
                setUp.Method = model.Method;
                setUp.Tool = model.Tool;
                setUp.Time = model.Time;
                setUp.Freq = model.Freq;
                setUp.IsActive = true;
                if (fileOPL != null) 
                {
                    setUp.FileOPL = SaveUploadedFile(fileOPL);
                }
                else
                {
                    setUp.FileOPL = model.FileOPL;
                }
                setUp.ModifyBy = user;
                setUp.ModifyDate = DateTime.Now;
                setUp.Approve1 = false;
                setUp.Approve2 = false;
                setUp.ApproveDate1 = null;
                setUp.ApproveDate2 = null;
                setUp.ApproveUser1 = null;
                setUp.ApproveUser2 = null;

                db.SaveChanges();
                return true;
            }catch (Exception ex) { return false; }
            
        }
        public bool ApproveSetUp(CILSetUp setUp)
        {
            try
            {
                var model= db.CILSetUps.Find(setUp.ID);
                model.Approve1 = setUp.Approve1;
                model.ApproveUser1 = setUp.ApproveUser1;
                model.ApproveDate1 = setUp.ApproveDate1;

                model.Approve2 = setUp.Approve2;
                model.ApproveUser2 = setUp.ApproveUser2;
                model.ApproveDate2 = setUp.ApproveDate2;

                db.SaveChanges();
                return true;

            }
            catch (Exception ex) { return false; }
        }
        public IEnumerable<CILSetUp> getAll() {
            return db.CILSetUps.ToList();
        }
        public IEnumerable<CILSetUp> getAllDevcie(long id)
        {
            return db.CILSetUps.Where(x=>x.DeviceId == id && x.IsActive == true).ToList();
        }
        public long Create(CILSetUp model, string user, HttpPostedFileBase fileOPL)
        {
            try
            {

                model.CreateDate = DateTime.Now;
                model.CreateBy = user;
                model.IsActive = true;
                if (fileOPL != null && fileOPL.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(fileOPL);
                    model.FileOPL = fileName; 
                }
                
                db.CILSetUps.Add(model);
                db.SaveChanges();
                return model.ID;
            }
            catch (Exception ex) { return 0; }
        }
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/CIL")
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
