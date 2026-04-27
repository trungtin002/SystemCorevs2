using Model.EF;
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
    public class FactoryMapsDao
    {
        DataAccess db = null;
        public FactoryMapsDao()
        {
            db = new DataAccess();
        }
        public FactoryMaps Detail(long id)
        {
            return db.FactoryMaps.Find(id);
        }
        public bool Insert(FactoryMaps entity, HttpPostedFileBase ImgMap)
        {
            try
            {
                if (ImgMap != null && ImgMap.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(ImgMap);
                    entity.Map = fileName;
                }

                db.FactoryMaps.Add(entity);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return false;
            }
        }
        public long Edit(FactoryMaps entity, HttpPostedFileBase ImgMap) 
        {
            try
            {
                var map = db.FactoryMaps.Find(entity.ID);
                if (ImgMap != null && ImgMap.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(ImgMap);
                    entity.Map = fileName;
                    map.Map = entity.Map;
                }
                map.Name = entity.Name;
                db.SaveChanges();
                return map.ID;
            }catch { return 0; }
        }
        public bool DeleteMap(long id) { 
           

            try
            {
                var model = db.FactoryMaps.Find(id);
                db.FactoryMaps.Remove(model);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }
        public IEnumerable<FactoryMaps> GetListFactoryMaps()
        {
            return db.FactoryMaps.ToList();
        }
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/FactoryMaps")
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
