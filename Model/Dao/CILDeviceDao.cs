using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Model.Dao
{
    public class CILDeviceDao
    {
        DataAccess db = null;
        public CILDeviceDao()
        {
            db = new DataAccess();
        }
        public CILDevice FindID(long id)
        {
            return db.CILDevices.Find(id);
        }
        public List<CILDevice> GetCILDevices() 
        {
            return db.CILDevices.ToList();    
        }
        public long Insert(CILDevice cILDevice, string user, HttpPostedFileBase fileCIL) 
        {
            try
            {
                bool exists = db.CILDevices.Any(x =>
                   x.DeviceName.ToLower() == cILDevice.DeviceName.ToLower() &&
                   x.Line.ToLower() == cILDevice.Line.ToLower() &&
                   x.Factory.ToLower() == cILDevice.Factory.ToLower());
                if (exists)
                {
                    return 0; 
                }
                cILDevice.CreateDate = DateTime.Now;
                cILDevice.CreateBy = user;
                if (fileCIL != null && fileCIL.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(fileCIL);
                    cILDevice.FileCIL = fileName;
                }

                db.CILDevices.Add(cILDevice);
                db.SaveChanges();
                return cILDevice.Id;
            }
            catch (Exception ex){return 0;}
        }
        public string Edit(CILDevice device, HttpPostedFileBase fileCIL)
        {
            try
            {
                var model = db.CILDevices.Find(device.Id);
                model.DeviceName = device.DeviceName;
                model.Factory = device.Factory;
                model.Line = device.Line;
                if (fileCIL != null && fileCIL.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(fileCIL);
                    model.FileCIL = fileName;
                }

                db.SaveChanges();
                return model.CreateBy;
            }catch (Exception ex){return "error";}
           
        }
        public bool CheckApp(long id)
        {
            var model = db.CILSetUps.Where(x => x.DeviceId == id).ToList();

            if (model.Count == 0)
            {
                return false;
            }

            bool allApproved = model.All(x => x.Approve1  && x.Approve2);

            return allApproved;
        }
        public IEnumerable<CILDevice> GetAll( string searchString,string type,string type1, int page, int pageSize) 
        {
            var model =  db.CILDevices.OrderByDescending(x => x.Id).ToList();
            if (!string.IsNullOrEmpty(searchString)) 
            {
                model = model.Where(x=>x.DeviceName.Contains(searchString) || x.Line.Contains(searchString) || x.Factory.Contains(searchString)).ToList();
            }
            if (!string.IsNullOrEmpty(type))
            {
                model = model.Where(x => x.Line != null &&
                    x.Line.Trim().ToLower().Contains(type.ToLower())).ToList();
            }
            if (!string.IsNullOrEmpty(type1))
            {
                model = model.Where(x => x.Factory != null &&
                    x.Factory.Trim().ToLower().Contains(type1.ToLower())).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<CILDevice> GetAllM(string searchString, DateTime? targetDate, string type, string type1, int page, int pageSize)
        {
            var model = (from d in db.CILDevices
                         join s in db.CILSetUps on d.Id equals s.DeviceId
                         join c in db.CILSchedules on s.ID equals c.SetId into ff
                         from c in ff.DefaultIfEmpty()
                         where (targetDate == null ||
                               DbFunctions.TruncateTime(c.ActionDate) == DbFunctions.TruncateTime(targetDate.Value)) && c.Result == null
                         select d)
                         .Distinct()
                         .OrderByDescending(x => x.Id)
                         .ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.DeviceName.Contains(searchString) ||
                                         x.Line.Contains(searchString) ||
                                         x.Factory.Contains(searchString)).ToList();
            }

            if (!string.IsNullOrEmpty(type))
            {
                model = model.Where(x => x.Line.Contains(type)).ToList();
            }

            if (!string.IsNullOrEmpty(type1))
            {
                model = model.Where(x => x.Factory.Contains(type1)).ToList();
            }

            return model.ToPagedList(page, pageSize);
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
