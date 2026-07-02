using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using Model.Code;
using System.Web;
using System.IO;
using System.Text.RegularExpressions;
using System.Data.Entity;

namespace Model.Dao
{
    public class DocumentDao
    {
        DataAccess db = null;
        public DocumentDao()
        {
            db = new DataAccess();
        }
        public long Insert(Document item)
        {
            db.Documents.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public long Insert(Document item, HttpPostedFileBase fileUpload)
        {
            // Nếu có tệp đính kèm được chọn
            if (fileUpload != null && fileUpload.ContentLength > 0)
            {
                string relativeFolder = "~/Data/TaiLieu";
                string originalFileName = Path.GetFileName(fileUpload.FileName);
                string extension = Path.GetExtension(originalFileName);
                string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                // Làm sạch tên file để loại bỏ ký tự đặc biệt
                string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");
                string safeFileName = cleanName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;

                string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Path.Combine(folderPath, safeFileName);
                fileUpload.SaveAs(fullPath);

                item.Link = "/Data/TaiLieu/" + safeFileName; // Lưu đường dẫn tương đối
            }
            return Insert(item);
        }
        public bool Update(Document entity)
        {
            try
            {
                var temp = db.Documents.Find(entity.ID);
                temp.Name = entity.Name;
                temp.Link = entity.Link;
                temp.CateID = entity.CateID;
                temp.Description = entity.Description;
                temp.Feature = entity.Feature;
                temp.Keyword = entity.Keyword;
                temp.Link2 = entity.Link2;
                temp.DateIssued = entity.DateIssued;
                temp.DocID = entity.DocID;
                temp.Disable = entity.Disable;
                temp.TestID = entity.TestID;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public Document ViewDetail(long id)
        {
            return db.Documents.Find(id);
        }
        public IEnumerable<Dropdownlist2> ListAll()
        {
            var model = (from a in db.Documents                        
                         where a.Disable == false
                         orderby a.ID descending
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),                             
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public bool Delete(long id)
        {
            try
            {
                var cate = db.Documents.Find(id);
                db.Documents.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public IEnumerable<DocumentView1> ViewListPage(string searchString, int page, int pageSize)
        {

            var model = (from a in db.Documents
                         join b in db.CategoryDocuments
                             on a.CateID equals b.ID
                         where a.Disable == false
                         orderby a.ID descending
                         select new DocumentView1
                         {
                             ID = a.ID,
                             Keyword = a.Keyword,
                             CateName=b.Name,
                             Name = a.Name,
                             Link=a.Link,
                             Link2=a.Link2,
                             DateIssued=a.DateIssued,
                             CreateBy=a.CreateBy,
                             Feature=a.Feature,
                             DocID=a.DocID,
                             TestID=a.TestID,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.DocID == tid || x.ID==tid);
                }
                catch
                {
                    model = model.Where(x => x.Name.Contains(searchString) || x.Keyword.Contains(searchString) || x.CateName.Contains(searchString));
                }
                model = model.OrderBy(x => x.Name);

            }

            return model.ToPagedList(page, pageSize);

        }
        /// <summary>
        /// Lấy danh sách tài liệu đào tạo (CateID = 9) có phân trang và tìm kiếm (Server-side filtering, No-tracking)
        /// </summary>
        public IEnumerable<DocumentView1> ViewListTrainingPage(string searchString, int page, int pageSize)
        {
            var model = (from a in db.Documents.AsNoTracking()
                         join b in db.CategoryDocuments.AsNoTracking()
                             on a.CateID equals b.ID
                         where a.Disable == false && a.CateID == 9
                         orderby a.ID descending
                         select new DocumentView1
                         {
                             ID = a.ID,
                             Keyword = a.Keyword,
                             CateName = b.Name,
                             Name = a.Name,
                             Link = a.Link,
                             Link2 = a.Link2,
                             DateIssued = a.DateIssued,
                             CreateBy = a.CreateBy,
                             Feature = a.Feature,
                             DocID = a.DocID,
                             TestID = a.TestID,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.DocID == tid || x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.Name.Contains(searchString) || x.Keyword.Contains(searchString));
                }
                model = model.OrderBy(x => x.Name);
            }

            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentView1> ListFeature(int sl)
        {

            var model = (from a in db.Documents
                         where a.Feature == true && a.Disable == false
                         orderby a.ID descending
                         select new DocumentView1
                         {
                             ID = a.ID,
                             Keyword = a.Keyword,
                             Name = a.Name,
                             Link = a.Link,
                         });

            return model.Take(sl).ToList();

        }
        public IEnumerable<Document> SearchName(string name)
        {
            return db.Documents.Where(x => x.Name.Contains(name) && x.Disable == false).Take(20).ToList();
        }
        public IEnumerable<Dropdownlist5> ListNameAll()
        {
            var model = (from a in db.Documents
                         where a.Disable==false || a.ID==1
                         orderby a.ID 
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<DocumentReaded1> SearchAdvance1(string docid, string perid, string depid, string ngay1, string ngay2)
        {

            var model = (from dp in db.DocumentPersonals
                         join d in db.Documents
                          on dp.DocID equals d.ID
                         join p in db.Personals
                         on dp.PerID equals p.ID
                         join pg in db.PersonalGroups
                          on p.GroupID equals pg.ID
                         where dp.Readed==true && dp.ModifyDate != null
                         orderby dp.DocID descending
                         select new DocumentReaded1
                         {
                             DateRead=dp.ModifyDate,
                             DepID=p.GroupID,
                             DepName=pg.Name,
                             DocID=dp.DocID,
                             DocName=d.Name,
                             PerID=dp.PerID,
                             PerName=p.Name,

                         });
            if (perid != null && perid != "")
            {
                 model = model.Where(x => x.PerID == perid);
            }
            if (docid != null && docid != "")
            {
                long temp = Convert.ToInt64(docid);
                model = model.Where(x => x.DocID == temp);
            }
            if (depid != null && depid != "")
            {
                long temp = Convert.ToInt64(depid);
                model = model.Where(x => x.DepID == temp);
            }

            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.DateRead >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.DateRead <= temp);
            }
            return model.ToList();

        }
        public IEnumerable<DocumentReaded2> SearchAdvance2(string docid, string perid, string depid)
        {

            var model = (from a in db.DocumentPositions
                         join b in db.Personals
                          on a.PosID equals b.IDPosition
                         join c in db.Documents
                         on a.DocID equals c.ID
                         join d in db.Positions
                          on a.PosID equals d.ID
                         join e in db.PersonalGroups
                          on b.GroupID equals e.ID
                         where a.Status1 == true && b.Status==true
                         orderby a.DocID descending
                         select new DocumentReaded2
                         {
                             DepID=b.GroupID,
                             DocID=a.DocID,
                             DocName=c.Name,
                             PerID=b.ID,
                             PerName=b.Name,
                             PosID=a.PosID,
                             PosName=d.Name,
                             StartDate=b.StartDate,                           
                             PDepID=e.ParentID,
                             DepName=e.Name,
                         });
            if (perid != null && perid != "")
            {
                model = model.Where(x => x.PerID == perid);
            }
            if (docid != null && docid != "")
            {
                long temp = Convert.ToInt64(docid);
                model = model.Where(x => x.DocID == temp);
            }
            if (depid != null && depid != "")
            {
                long temp = Convert.ToInt64(depid);
                model = model.Where(x => x.DepID == temp || x.PDepID==temp);
            }
          
            return model.ToList();

        }
        public IEnumerable<DocumentView1> SearchAdvance3(long posid)
        {

            var model = (from a in db.DocumentPositions
                         join b in db.Documents
                             on a.DocID equals b.ID
                          join c in db.CategoryDocuments
                               on b.CateID equals c.ID
                         where b.Disable == false && a.Status1==true &&  a.PosID == posid
                         orderby a.DocID descending
                         select new DocumentView1
                         {
                             ID = b.ID,
                             Keyword = b.Keyword,
                             CateName = c.Name,
                             Name = b.Name,
                             Link = b.Link,
                             Link2 = b.Link2,
                             DateIssued = b.DateIssued,
                             CreateBy = b.CreateBy,
                             Feature = b.Feature,
                             DocID = b.DocID,
                             TestID = b.TestID,
                         });

            return model.ToList();

        }
    }
}
