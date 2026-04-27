using Model.EF;
using Model.View;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Model.Dao
{
    public class DefectHandlingDao
    {
        DataAccess db = null;
        public DefectHandlingDao() { db = new DataAccess(); }
        public IEnumerable<Dropdownlist2> ListNameDevice()
        {
            var model = (from a in db.Devices
                         where a.Type == "SXEP"
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public DefectHandling ViewDetail(long id)
        {
            return db.DefectHandlings.Find(id);
        }
        public int CountTicket(string user)
        {
            var model = db.DefectHandlings.Where(x => x.CreateBy == user).Count();
            return model;
        }
        public bool UpdateComplete(long id, DefectHandling entity, HttpPostedFileBase fileComplete, string user)
        {
            var model = ViewDetail(id);
            if (model != null)
            {
                if (fileComplete != null && fileComplete.ContentLength > 0)
                {
                    string fileName = SaveUploadedFile(fileComplete);
                    model.ImageComplete = fileName;
                }
                model.SolutionDes = entity.SolutionDes;
                model.ModifyBy = user;
                model.ModifyDate = DateTime.Now;
                model.Status = entity.Status;
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public long Insert(DefectHandling entity, FixRequest fix, HttpPostedFileBase fileImage, string username, string usercode)
        {
            if (!string.IsNullOrEmpty(fix.Receiver))
            {
                if (fileImage != null && fileImage.ContentLength > 0)
                {
                    string relativeFolder = "~/Data/FixRequest";
                    string fileName = SaveUploadedFile(fileImage, relativeFolder);
                    fix.Image = fileName;
                }
                fix.CreateBy = username;
                fix.CreateDate = DateTime.Now;
                fix.Status = true;
                db.FixRequests.Add(fix);
                db.SaveChanges();
                entity.FixRequestID = fix.ID;
            }

            if (fileImage != null && fileImage.ContentLength > 0)
            {
                string fileName = SaveUploadedFile(fileImage);
                entity.ImageDefect = fileName;
            }
            entity.CreateBy = usercode;
            entity.CreateDate = DateTime.Now;
            db.DefectHandlings.Add(entity);
            db.SaveChanges();
            return entity.ID;

        }
        public IEnumerable<DefectHandlingIndex> GetIndex(string searching, int? type, int page, int pageSize)
        {
            var query = from d in db.DefectHandlings
                        join e in db.Devices on d.DeviceID equals e.ID
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        join f in db.FixRequests on d.FixRequestID equals f.ID into df
                        from fix in df.DefaultIfEmpty()
                        select new DefectHandlingIndex
                        {
                            CreateImage = p.Image,
                            ID = d.ID,
                            DeviceID = d.DeviceID,
                            DeviceName = e.Name,
                            DefectType = d.DefectType,
                            Factory = d.Factory,
                            CreateBy = d.CreateBy,
                            CreateName = p.Name,
                            CreateDate = d.CreateDate,
                            FixRequestID = fix.ID == 0 ? 0 : fix.ID,
                            ModifyBy = d.ModifyBy,
                            ModifyDate = d.ModifyDate,
                            GroupID = pg.ID,
                            
                        };

            if (!string.IsNullOrEmpty(searching))
            {
                query = query.Where(x => x.ID.ToString().Contains(searching) || x.DeviceName.Contains(searching));
            }

            switch (type)
            {
                case 1: query = query.Where(x => x.ModifyBy == null); break;
                case 2: query = query.Where(x => x.ModifyBy != null); break;
                case 3: query = query.Where(x => x.DefectType == 7); break;
                case 4: query = query.Where(x => x.DefectType == 5); break;
                case 5: query = query.Where(x => x.ModifyBy == null && x.CreateDate >= DateTime.Now.AddDays(-30)); break;
            }

            return query.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public IEnumerable<DefectHandlingIndex> GetIndexSearching(string searching, int? boPhan, string phanXuong, int? thietBi, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay, int page, int pageSize)
        {
            //if(tuNgay == null && denNgay == null)
            //{
            //    return new List<DefectHandlingIndex>().ToPagedList(page, pageSize);
            //}
            var query = from d in db.DefectHandlings
                        join e in db.Devices on d.DeviceID equals e.ID
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        join f in db.FixRequests on d.FixRequestID equals f.ID into df
                        from fix in df.DefaultIfEmpty()
                        join u in db.Personals on d.ModifyBy equals u.ID into ff
                        from us in ff.DefaultIfEmpty()
                        select new DefectHandlingIndex
                        {
                            CreateImage = p.Image,
                            ID = d.ID,
                            DeviceID = d.DeviceID,
                            DeviceName = e.Name,
                            DefectType = d.DefectType,
                            Factory = d.Factory,
                            CreateBy = d.CreateBy,
                            CreateName = p.Name,
                            CreateDate = d.CreateDate,
                            FixRequestID = fix.ID == 0 ? 0 : fix.ID,
                            ModifyBy = d.ModifyBy,
                            ModifyDate = d.ModifyDate,
                            GroupID = pg.ID,
                            ModifyImage = us.Image
                        };

            if (boPhan.HasValue) query = query.Where(x => x.GroupID == boPhan);

            if (!string.IsNullOrEmpty(phanXuong)) query = query.Where(x => x.Factory == phanXuong);

            if (!string.IsNullOrEmpty(searching)) query = query.Where(x => x.ID.ToString() == searching);

            if (thietBi.HasValue) query = query.Where(x => x.DeviceID == thietBi);

            if (loaiDefect.HasValue) query = query.Where(x => x.DefectType == loaiDefect);

            if (!string.IsNullOrEmpty(nguoiPhatHien)) query = query.Where(x => x.CreateBy == nguoiPhatHien);
            if (!string.IsNullOrEmpty(nguoiKhacPhuc)) query = query.Where(x => x.ModifyBy == nguoiKhacPhuc);

            if (trangThai == 1) query = query.Where(x => x.ModifyBy == null);
            else if (trangThai == 2) query = query.Where(x => x.ModifyBy != null);

            if(tuNgay != null && denNgay != null)
            {
                query = query.Where(x => x.CreateDate >= tuNgay && x.CreateDate <= denNgay);
            }

            return query.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }

        public IEnumerable<DefectHandlingDashBoard> DashBoard( int? boPhan,  string phanXuong, int? thietBi, int? loaiDefect,  string nguoiPhatHien, string nguoiKhacPhuc,  int? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = from d in db.DefectHandlings
                        join e in db.Devices on d.DeviceID equals e.ID
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        select new 
                        {
                            GroupID = pg.ID,
                            GroupName = pg.Name,
                            DefectType = d.DefectType,
                            Status = d.Status,
                            CreateDate = d.CreateDate,
                            CreateBy = d.CreateBy,
                            DeviceID = e.ID,
                            Factory = d.Factory,
                            ModifyBy = d.ModifyBy 
                        };

            if (boPhan.HasValue)
                query = query.Where(x => x.GroupID == boPhan.Value);

            if (!string.IsNullOrEmpty(phanXuong))
                query = query.Where(x => x.Factory == phanXuong);

            if (thietBi.HasValue)
                query = query.Where(x => x.DeviceID == thietBi.Value);

            if (loaiDefect.HasValue)
                query = query.Where(x => x.DefectType == loaiDefect.Value);

            if (!string.IsNullOrEmpty(nguoiPhatHien))
                query = query.Where(x => x.CreateBy == nguoiPhatHien);

            if (!string.IsNullOrEmpty(nguoiKhacPhuc))
                query = query.Where(x => x.ModifyBy == nguoiKhacPhuc);

            if (trangThai.HasValue)
            {
                if (trangThai == 2) 
                    query = query.Where(x => x.Status == "Done");
                else if (trangThai == 1) 
                    query = query.Where(x => x.Status != "Done");
            }

            if (tuNgay.HasValue)
                query = query.Where(x => x.CreateDate >= tuNgay.Value);

            if (denNgay.HasValue)
                query = query.Where(x => x.CreateDate <= denNgay.Value);

            var rawData = query.ToList();
            var stats = rawData.GroupBy(x => x.GroupName)
                .Select(g => new DefectHandlingDashBoard
                {
                    GroupName = g.Key,
                    TotalDefects = g.Count(),
                    AvgDefectsPerPerson = Math.Round((double)g.Count() / g.Select(x => x.CreateBy).Distinct().Count(), 2),
                    SafetyDefects = g.Count(x => x.DefectType == 7),
                    QualityDefects = g.Count(x => x.DefectType == 5),
                    OpenDefectRate = Math.Round((double)g.Count(x => x.Status != "Done") / g.Count() * 100, 2),
                    OpenDefectOver30Days = g.Count(x => x.Status != "Done" && (DateTime.Now - x.CreateDate).TotalDays > 30)
                }).ToList();

            return stats;
        }
        public List<DefectHandlingChart> GetDefectCountByEmployee( int? boPhan, string phanXuong,int? thietBi, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc,int? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = from d in db.DefectHandlings
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        join e in db.Devices on d.DeviceID equals e.ID
                        select new
                        {
                            p.Name,
                            p.ID,
                            GroupID = pg.ID,
                            Factory = d.Factory,
                            DeviceID = e.ID,
                            d.DefectType,
                            d.Status,
                            d.CreateDate,
                            d.CreateBy,
                            d.ModifyBy
                        };
            if (boPhan.HasValue)
                query = query.Where(x => x.GroupID == boPhan.Value);

            if (!string.IsNullOrEmpty(phanXuong))
                query = query.Where(x => x.Factory == phanXuong);

            if (thietBi.HasValue)
                query = query.Where(x => x.DeviceID == thietBi.Value);

            if (loaiDefect.HasValue)
                query = query.Where(x => x.DefectType == loaiDefect.Value);

            if (!string.IsNullOrEmpty(nguoiPhatHien))
                query = query.Where(x => x.CreateBy == nguoiPhatHien);

            if (!string.IsNullOrEmpty(nguoiKhacPhuc))
                query = query.Where(x => x.ModifyBy == nguoiKhacPhuc);

            if (trangThai.HasValue)
            {
                if (trangThai == 2)
                    query = query.Where(x => x.Status == "Done");
                else if (trangThai == 1)
                    query = query.Where(x => x.Status != "Done");
            }

            if (tuNgay.HasValue)
                query = query.Where(x => x.CreateDate >= tuNgay.Value);

            if (denNgay.HasValue)
                query = query.Where(x => x.CreateDate <= denNgay.Value);

            var data = query
                .GroupBy(x => x.Name)
                .Select(g => new DefectHandlingChart
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

            return data;
        }
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/DefectHandling")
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
