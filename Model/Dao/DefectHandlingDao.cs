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
        public bool CheckComplete(long id)
        {
            return db.FixRequests.Find(id).Completed;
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
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        join f in db.FixRequests on d.FixRequestID equals f.ID into df
                        from fix in df.DefaultIfEmpty()
                        select new DefectHandlingIndex
                        {
                            CreateImage = p.Image,
                            ID = d.ID,
                            DeviceName = d.DeviceName,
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
        public IEnumerable<DefectHandlingIndex> GetIndexSearching(string searching, int? boPhan, string phanXuong, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay, int page, int pageSize)
        {
            //if(tuNgay == null && denNgay == null)
            //{
            //    return new List<DefectHandlingIndex>().ToPagedList(page, pageSize);
            //}
            var query = from d in db.DefectHandlings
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
                            DeviceName = d.DeviceName,
                            DefectType = d.DefectType,
                            Factory = d.Factory,
                            CreateBy = d.CreateBy,
                            CreateName = p.Name,
                            CreateDate = d.CreateDate,
                            FixRequestID = fix.ID == 0 ? 0 : fix.ID,
                            ModifyBy = d.ModifyBy,
                            ModifyDate = d.ModifyDate,
                            GroupID = pg.ID,
                            ModifyImage = us.Image,
                            FixRequestCompleted = fix.Completed
                        };

            if (boPhan.HasValue)
            {
                var groupIds = db.PersonalGroups.Where(g => g.ID == boPhan.Value || g.ParentID == boPhan.Value).Select(g => g.ID).ToList();
                query = query.Where(x => groupIds.Contains(x.GroupID));
            }

            if (!string.IsNullOrEmpty(phanXuong)) query = query.Where(x => x.Factory == phanXuong);

            if (!string.IsNullOrEmpty(searching)) query = query.Where(x => x.ID.ToString() == searching);

            if (loaiDefect.HasValue) query = query.Where(x => x.DefectType == loaiDefect);

            if (!string.IsNullOrEmpty(nguoiPhatHien)) query = query.Where(x => x.CreateBy == nguoiPhatHien);
            if (!string.IsNullOrEmpty(nguoiKhacPhuc)) query = query.Where(x => x.ModifyBy == nguoiKhacPhuc);

            if (trangThai == 1) query = query.Where(x => x.ModifyBy == null);
            else if (trangThai == 2) query = query.Where(x => x.ModifyBy != null);

            if (tuNgay != null && denNgay != null)
            {
                query = query.Where(x => x.CreateDate >= tuNgay && x.CreateDate <= denNgay);
            }

            return query.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }

        public IEnumerable<DefectHandlingDashBoard> DashBoard(int? boPhan, string phanXuong, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = from d in db.DefectHandlings
                        join p in db.Personals on d.CreateBy equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        where p.GroupID2.CompareTo("1") >= 0
                                && p.GroupID2.CompareTo("9") <= 0
                        select new
                        {
                            GroupID = pg.ID,
                            GroupName = pg.Name,
                            DefectType = d.DefectType,
                            Status = d.Status,
                            CreateDate = d.CreateDate,
                            CreateBy = d.CreateBy,
                            Factory = d.Factory,
                            ModifyBy = d.ModifyBy
                        };

            if (boPhan.HasValue)
            {
                var groupIds = db.PersonalGroups.Where(g => g.ID == boPhan.Value || g.ParentID == boPhan.Value).Select(g => g.ID).ToList();
                query = query.Where(x => groupIds.Contains(x.GroupID));
            }

            if (!string.IsNullOrEmpty(phanXuong))
                query = query.Where(x => x.Factory == phanXuong);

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
            var groupIdsInData = rawData.Select(x => x.GroupID).Distinct().ToList();

            var employeeCounts = db.Personals
                .Where(p => groupIdsInData.Contains(p.GroupID) && p.GroupID2.Length == 1 && string.Compare(p.GroupID2, "1") >= 0 && string.Compare(p.GroupID2, "9") <= 0 && p.Status == true)
                .GroupBy(p => p.GroupID)
                .Select(g => new { GroupID = g.Key, Count = g.Count() })
                .ToDictionary(g => g.GroupID, g => g.Count);

            var stats = rawData.GroupBy(x => new { x.GroupName, x.GroupID })
                .Select(g => {
                    int totalEmp = employeeCounts.ContainsKey(g.Key.GroupID) ? employeeCounts[g.Key.GroupID] : 0;
                    double avg = totalEmp > 0 ? Math.Round((double)g.Count() / totalEmp, 2) : 0;

                    return new DefectHandlingDashBoard
                    {
                        GroupName = g.Key.GroupName,
                        GroupID = g.Key.GroupID,
                        TotalDefects = g.Count(),
                        AvgDefectsPerPerson = avg,
                        SafetyDefects = g.Count(x => x.DefectType == 7),
                        QualityDefects = g.Count(x => x.DefectType == 5),
                        OpenDefectRate = g.Count() > 0 ? Math.Round((double)g.Count(x => x.Status != "Done") / g.Count() * 100, 2) : 0,
                        OpenDefectOver30Days = g.Count(x => x.Status != "Done" && (DateTime.Now - x.CreateDate).TotalDays > 30)
                    };
                }).ToList();

            return stats;
        }
        public List<DefectHandlingChart> GetDefectCountByEmployee(int? boPhan, string phanXuong, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var personQuery = db.Personals
                .Where(p => p.Status == true &&
                            p.GroupID2.Length == 1 &&
                            string.Compare(p.GroupID2, "1") >= 0 &&
                            string.Compare(p.GroupID2, "9") <= 0);
            if (boPhan.HasValue)
            {
                var groupIds = db.PersonalGroups.Where(g => g.ID == boPhan.Value || g.ParentID == boPhan.Value).Select(g => g.ID).ToList();
                personQuery = personQuery.Where(p => groupIds.Contains(p.GroupID));
            }
            if (!string.IsNullOrEmpty(nguoiPhatHien))
            {
                personQuery = personQuery.Where(p => p.ID == nguoiPhatHien);
            }

            var persons = personQuery.Select(p => new { p.ID, p.Name }).ToList();

            var defectQuery = db.DefectHandlings.AsQueryable();

            if (!string.IsNullOrEmpty(phanXuong))
                defectQuery = defectQuery.Where(x => x.Factory == phanXuong);

            if (loaiDefect.HasValue)
                defectQuery = defectQuery.Where(x => x.DefectType == loaiDefect.Value);

            if (!string.IsNullOrEmpty(nguoiPhatHien))
                defectQuery = defectQuery.Where(x => x.CreateBy == nguoiPhatHien);

            if (!string.IsNullOrEmpty(nguoiKhacPhuc))
                defectQuery = defectQuery.Where(x => x.ModifyBy == nguoiKhacPhuc);

            if (trangThai.HasValue)
            {
                if (trangThai == 2)
                    defectQuery = defectQuery.Where(x => x.Status == "Done");
                else if (trangThai == 1)
                    defectQuery = defectQuery.Where(x => x.Status != "Done");
            }

            if (tuNgay.HasValue)
                defectQuery = defectQuery.Where(x => x.CreateDate >= tuNgay.Value);

            if (denNgay.HasValue)
                defectQuery = defectQuery.Where(x => x.CreateDate <= denNgay.Value);

            var defectStats = defectQuery.GroupBy(d => d.CreateBy)
                                         .Select(g => new { CreateBy = g.Key, Count = g.Count() })
                                         .ToList();

            var data = persons.Select(p => new DefectHandlingChart
            {
                Label = p.Name,
                Value = defectStats.FirstOrDefault(d => d.CreateBy == p.ID)?.Count ?? 0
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
