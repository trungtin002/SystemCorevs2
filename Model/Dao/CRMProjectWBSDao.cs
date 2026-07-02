using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.EF;

namespace Model.Dao
{
    public class CRMProjectWBSDao
    {
        DataAccess db = null;
        public CRMProjectWBSDao()
        {
            db = new DataAccess();
        }

        public List<CRMProjectWBS> ListAll(string userName)
        {
            var query = (from wbs in db.CRMProjectWBSs
                         where wbs.CreateBy == userName || (wbs.SharedTo != null && wbs.SharedTo.Contains("," + userName + ","))
                         join u in db.Users on wbs.CreateBy equals u.Username into wu
                         from u in wu.DefaultIfEmpty()
                         join p in db.Personals on u.CodeID equals p.ID into up
                         from p in up.DefaultIfEmpty()
                         orderby wbs.CreateDate descending
                         select new 
                         {
                             WBS = wbs,
                             Image = p != null ? p.Image : ""
                         }).ToList();

            var result = new List<CRMProjectWBS>();
            var projectData = db.Projects.Select(x => new { x.ID, x.TotalMold, x.TotalPart }).ToList();

            foreach (var item in query)
            {
                var w = item.WBS;
                w.CreatorImage = item.Image;
                
                int tMold = 0;
                int tPart = 0;
                int tProj = 0;

                if (!string.IsNullOrEmpty(w.ListProject))
                {
                    var ids = w.ListProject.Split(',').Where(x => !string.IsNullOrWhiteSpace(x)).Select(long.Parse).ToList();
                    tProj = ids.Count;
                    var relatedProjects = projectData.Where(p => ids.Contains(p.ID)).ToList();
                    tMold = relatedProjects.Sum(p => p.TotalMold);
                    tPart = relatedProjects.Sum(p => p.TotalPart);
                }

                w.TotalMold = tMold;
                w.TotalPart = tPart;
                w.TotalProject = tProj;
                
                result.Add(w);
            }
            return result;
        }

        public CRMProjectWBS ViewDetail(long id)
        {
            return db.CRMProjectWBSs.Find(id);
        }

        public long Insert(CRMProjectWBS entity)
        {
            db.CRMProjectWBSs.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }

        public bool Update(CRMProjectWBS entity)
        {
            try
            {
                var wbs = db.CRMProjectWBSs.Find(entity.ID);
                wbs.NameWBS = entity.NameWBS;
                wbs.ListProject = entity.ListProject;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateShare(long id, string sharedTo)
        {
            try
            {
                var wbs = db.CRMProjectWBSs.Find(id);
                wbs.SharedTo = sharedTo;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(long id)
        {
            try
            {
                var wbs = db.CRMProjectWBSs.Find(id);
                db.CRMProjectWBSs.Remove(wbs);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Project> GetProjectsByIds(List<long> ids)
        {
            if (ids == null || ids.Count == 0)
                return new List<Project>();
            return db.Projects.Where(x => ids.Contains(x.ID)).ToList();
        }

        /// <summary>
        /// Lấy danh sách WBS gom nhóm theo Khách hàng
        /// </summary>
        public List<CRMProjectWBS> ListAllCustomerWBS()
        {
            // Lấy danh sách các dự án không phải là key/milestone và thuộc loại KD
            // Chỉ select những cột cần thiết sử dụng AsNoTracking để tối ưu hóa bộ nhớ
            var projects = db.Projects
                             .AsNoTracking()
                             .Where(x => (x.IDPar == 0 || x.IDPar == null) && x.TypeP == "KD" && x.Customer != null && x.Customer != "")
                             .Select(x => new 
                             { 
                                 x.ID, 
                                 x.Customer, 
                                 x.TotalMold, 
                                 x.TotalPart,
                                 x.CreateDate,
                                 x.CreateBy
                             })
                             .ToList();

            // Group theo tên khách hàng ở bộ nhớ RAM
            var grouped = projects.GroupBy(x => x.Customer)
                                  .Select(g => new CRMProjectWBS
                                  {
                                      ID = Math.Abs(g.Key.GetHashCode()),
                                      NameWBS = g.Key,
                                      ListProject = string.Join(",", g.Select(x => x.ID)),
                                      CreateBy = g.OrderBy(x => x.CreateDate).FirstOrDefault()?.CreateBy ?? "System",
                                      CreateDate = g.Min(x => x.CreateDate),
                                      TotalProject = g.Count(),
                                      TotalMold = g.Sum(x => x.TotalMold),
                                      TotalPart = g.Sum(x => x.TotalPart),
                                      CreatorImage = ""
                                  })
                                  .OrderBy(x => x.NameWBS)
                                  .ToList();

            // Lấy thêm ảnh đại diện của người tạo đầu tiên để đồng bộ giao diện
            var usernames = grouped.Select(x => x.CreateBy).Distinct().ToList();
            var userImages = (from u in db.Users.AsNoTracking()
                              join p in db.Personals.AsNoTracking() on u.CodeID equals p.ID
                              where usernames.Contains(u.Username)
                              select new { u.Username, p.Image }).ToDictionary(x => x.Username, x => x.Image);

            foreach (var item in grouped)
            {
                if (userImages.TryGetValue(item.CreateBy, out var img))
                {
                    item.CreatorImage = img;
                }
            }

            return grouped;
        }

        /// <summary>
        /// Lấy chi tiết WBS của một Khách hàng
        /// </summary>
        public CRMProjectWBS GetWBSCustomerDetail(string customerName)
        {
            var projects = db.Projects
                             .AsNoTracking()
                             .Where(x => (x.IDPar == 0 || x.IDPar == null) && x.TypeP == "KD" && x.Customer == customerName)
                             .Select(x => new { x.ID, x.CreateDate, x.CreateBy })
                             .ToList();

            if (projects.Count == 0) return null;

            var wbs = new CRMProjectWBS
            {
                ID = Math.Abs(customerName.GetHashCode()),
                NameWBS = customerName,
                ListProject = string.Join(",", projects.Select(x => x.ID)),
                CreateBy = projects.OrderBy(x => x.CreateDate).FirstOrDefault()?.CreateBy ?? "System",
                CreateDate = projects.Min(x => x.CreateDate)
            };

            return wbs;
        }
    }
}
