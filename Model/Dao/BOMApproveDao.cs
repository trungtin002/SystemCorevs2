using Model.EF;
using Org.BouncyCastle.Crypto.Engines;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Model.Dao
{
    public class BOMApproveDao
    {
        DataAccess db = null;
        public BOMApproveDao()
        {
            db = new DataAccess();
        }
        public IEnumerable<BOMApproveDetail> ListRequest(string searchString, int type,int page, int pageSize)
        {
            var model1 = db.BOMApproves.Where(x => x.Type == 0).OrderByDescending(x=>x.ID);
            var model = new List<BOMApproveDetail> { };
            var itemDao = new ItemDao();
            var jobDao = new job_mstDao();
            foreach (var item in model1)
            {
                var check = jobDao.ViewDetail(item.BOMID, item.Suffix);
                var temp = new BOMApproveDetail
                {
                    ID = item.ID,
                    BOMID = item.BOMID,
                    CreateBy = item.CreateBy,
                    RequestNote = item.RequestNote,
                    RequestDate = item.RequestDate,
                    CreateDate = item.CreateDate,
                    BODApproveNote = item.BODApproveNote,
                    EndDate = item.EndDate,
                    RDApprove = item.RDApprove,
                    BODApprove = item.BODApprove,
                    BODApproveDate = item.BODApproveDate,
                    RDAppoveNote = item.RDAppoveNote,
                    RDApproveDate = item.RDApproveDate,
                    Suffix = item.Suffix
                };
                temp.ItemCode = check.item;
                temp.ItemName = itemDao.GetName(temp.ItemCode);
                model.Add(temp);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ItemCode.Contains(searchString) || x.ItemName.Contains(searchString) || x.BOMID.Contains(searchString)).ToList();
            }
            if(type == 1)
            {
                model = model.Where(x => x.RDApprove == null).ToList();
            }
            else if(type == 0)
            {
                model = model.Where(x => x.BODApprove == null && x.RDApprove == true).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public long Insert(BOMApprove item, HttpPostedFileBase fileResult)
        {
            //thêm file gia công hàng mẫu
            string folder = "~/Data/BOMApprove";

            string fileBeforeName = SaveUploadedFile(fileResult, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                item.FileResult = $"{folder.Replace("~", "")}/{fileBeforeName}";
            db.BOMApproves.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool UpdateExpixy(BOMApprove item)
        {
            var temp = ViewByID(item.ID);
            temp.CreateBy = item.CreateBy;
            temp.CreateDate = item.CreateDate;
            temp.BODApproveNote = item.BODApproveNote;
            temp.EndDate = item.EndDate;
            db.SaveChanges();
            return true;
        }
        public bool RDApprove(string user, int type, long id, string note)
        {
            var item = ViewByID(id);
            if (item.BODApprove != null)
            {
                return false;
            }
            if (type == 1)
            {
                item.RDApprove = true;
            }
            else if (type == 0 && !string.IsNullOrEmpty(note))
            {
                item.RDApprove = false;
            }
            else if (type == 0 && string.IsNullOrEmpty(note))
            {
                return false;
            }
            item.RDApproveUser = user;
            item.RDApproveDate = DateTime.Now;
            item.RDAppoveNote = note;
            db.SaveChanges();
            return true;
        }
        public bool BODApprove(long id, string user, int type, string note, DateTime starDate, DateTime endDate)
        {
            var item = ViewByID(id);
            if (type == 1)
            {
                item.BODApprove = true;
                item.StartDate = starDate;
                item.EndDate = endDate;
            }
            else if (type == 0 && !string.IsNullOrEmpty(note))
            {
                item.BODApprove = false;
            }
            else if (type == 0 && string.IsNullOrEmpty(note))
            {
                return false;
            }
            item.BODApproveUser = user;
            item.BODApproveDate = DateTime.Now;
            item.BODApproveNote = note;
            db.SaveChanges();

            return true;
        }
        //Xóa duyệt BOM
        public bool Cancel(long id)
        {
            var item = ViewByID(id);
            if(item.RDApprove == true)
            {
                return false;
            }
            db.BOMApproves.Remove(item);
            db.SaveChanges();
            return true;
        }
        //số lần gia hạn
        public int CountExtend(string bomID, int suffix)
        {
            return db.BOMApproves.Where(x=>x.BOMID == bomID && x.Suffix == suffix ).Count() - 1;
        }
        public BOMApprove ViewDetailNew(string bom, int suffix)
        {
            return db.BOMApproves.FirstOrDefault(x => x.BOMID == bom && x.Suffix == suffix && x.Type == 1);
        }
        public BOMApprove ViewDetailVer(string bom, int suffix)
        {
            return db.BOMApproves.FirstOrDefault(x => x.BOMID == bom && x.Suffix == suffix && x.Type == 0);
        }
        public BOMApprove ViewByID(long ID)
        {
            return db.BOMApproves.Find(ID);
        }
        public bool IsApproved(string bomId, int suffix, long id)
        {
            return db.BOMApproves.Any(x => x.BOMID == bomId
                                        && x.Suffix == suffix
                                        && x.ID < id
                                        && x.RDApprove == true
                                        && x.BODApprove == true);
        }
        //Lưu File
        public string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder)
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
