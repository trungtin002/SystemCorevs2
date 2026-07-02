using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Model.EF;
using Model.View;
using OfficeOpenXml;
using PagedList;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Model.Dao
{
    public class ProjectDao
    {
        DataAccess db = null;
        public ProjectDao()
        {
            db = new DataAccess();
        }
        public long Insert(Project item, string username)
        {
            try
            {
                item.CreateDate = DateTime.Now;
                item.CreateBy = username;
                item.Status = 0;
                db.Projects.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch
            {
                return 0;
            }
        }
        public string GetLastIDByType(string type)
        {
            try
            {
                return db.Projects.Where(x => x.Code.StartsWith(type)).OrderByDescending(x => x.Code).FirstOrDefault().Code;
            }
            catch { return type + "0000"; }
        }
        public bool DeleteKey(long id, long idpar)
        {
            try
            {
                var item = db.Projects.Find(id);
                if (item.IDPar == idpar)
                {
                    db.Projects.Remove(item);
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch
            {
                return false;
            }
        }
        public bool Update(Project item, string user)
        {
            try
            {
                var cate = db.Projects.Find(item.ID);
                if (user == cate.CreateBy)
                {
                    cate.Description = item.Description;
                    cate.Name = item.Name;
                    cate.StartDate = item.StartDate;
                    cate.EndDate = item.EndDate;
                    cate.Status = item.Status;
                    cate.Customer = item.Customer;
                    cate.Published = item.Published;
                    db.SaveChanges();
                    return true;
                }
                else
                { return false; }
            }
            catch
            {
                return false;
            }

        }
        public bool UpdateSP(Project item, string user)
        {
            try
            {
                var cate = db.Projects.Find(item.ID);
                if (user == cate.CreateBy)
                {
                    cate.Description = item.Description;
                    cate.Name = item.Name;
                    cate.StartDate = item.StartDate;
                    cate.Status = item.Status;
                    cate.Customer = item.Customer;
                    cate.Published = item.Published;
                    db.SaveChanges();
                    return true;
                }
                else
                { return false; }
            }
            catch
            {
                return false;
            }

        }
        public bool UpdateBase(long idpro, string keyname, string keystart, string keyend)
        {
            try
            {
                var cate = db.Projects.Find(idpro);
                cate.Name = keyname;
                cate.StartDate = Convert.ToDateTime(keystart);
                cate.EndDate = Convert.ToDateTime(keyend);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool CheckProjectExist(string idpro)
        {
            bool check = false;
            try
            {
                var pro = db.Projects.FirstOrDefault(x => x.Code == idpro);
                if (pro != null)
                { check = true; }
            }
            catch { }
            return check;
        }
        public bool UpdateListItem(long id, string listitem)
        {
            try
            {
                var cate = db.Projects.Find(id);
                cate.ListItem = listitem;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        /// <summary>
        /// Thêm
        /// </summary>
        public bool UpdateField(long id, string field, string value, string user)
        {
            try
            {
                var task = db.Tasks.Find(id);
                if (task == null) return false;

                bool hasCrud = false;
                if (task.IDPro.HasValue)
                {
                    var project = db.Projects.Find(task.IDPro.Value);
                    if (project != null)
                    {
                        if (project.CreateBy == user) hasCrud = true;
                        else
                        {
                            var mem = db.ProjectMembers.FirstOrDefault(x => x.IDPro == project.ID && x.IDUse == user);
                            if (mem != null && mem.Write == true) hasCrud = true;
                        }
                    }
                }

                bool isOwner = user == task.Owner;

                if (!hasCrud && !isOwner) return false;

                switch (field)
                {
                    case "TaskName":
                        if (hasCrud)
                            task.Subject = value;
                        break;

                    case "Owner":
                        if (hasCrud)
                            task.Owner = value;
                        break;

                    case "StartDate":
                        if (hasCrud)
                        {
                            if (!string.IsNullOrEmpty(value))
                            {
                                if (DateTime.TryParseExact(value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dt))
                                    task.StartDate = dt;
                                else
                                    task.StartDate = DateTime.Parse(value);
                            }
                        }
                        break;

                    case "Deadline":
                        if (hasCrud)
                        {
                            if (!string.IsNullOrEmpty(value))
                            {
                                if (DateTime.TryParseExact(value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dt))
                                    task.Deadline = dt;
                                else
                                    task.Deadline = DateTime.Parse(value);
                            }
                        }
                        break;

                    case "Note":
                        if (isOwner || hasCrud)
                            task.Note = value;
                        break;
                }

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool FinishTask(long id, Task item, string user)
        {
            try
            {
                var task = db.Tasks.Find(id);
                if (task == null) return false;

                bool isCreator = user == task.CreateBy;
                bool isOwner = user == task.Owner;

                if (!isCreator && !isOwner) return false;

                task.Rate = 100;
                task.Finish = item.Finish;
                task.Note = item.Note;

                task.Refuse = item.Refuse;
                task.Paused = item.Paused;
                task.Canceled = item.Canceled;

                if (item.Finish)
                {
                    task.FinishDate = DateTime.Now;
                }
                task.Imqualified = item.Imqualified;
                task.Review = item.Review;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DependTask(long id, long? taskCode)
        {
            try
            {
                var task = db.Tasks.Find(id);
                if (task == null) return false;
                if (taskCode == 0) taskCode = null;
                task.IDDep = taskCode;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public void ImportTasks(HttpPostedFileBase file, long rootProjectId, string user)
        {

            var projectMap = new Dictionary<string, long>();
            var taskMap = new Dictionary<string, long>();
            var skippedItems = new HashSet<string>();
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(file.InputStream))
            {
                var ws = package.Workbook.Worksheets[0];
                int rows = ws.Dimension.Rows;

                for (int row = 2; row <= rows; row++)
                {
                    string item = ws.Cells[row, 1].Text.Trim();
                    string name = ws.Cells[row, 2].Text.Trim();
                    int thucHien = int.TryParse(ws.Cells[row, 3].Text, out var th) ? th : 0;
                    string showReport = ws.Cells[row, 4].Text.Trim();
                    string key = ws.Cells[row, 5].Text.Trim();
                    string pic = ws.Cells[row, 6].Text.Trim();
                    
                    // Sử dụng hàm GetExcelDate để xử lý ngày tháng mạnh mẽ
                    DateTime? startDate = GetExcelDate(ws.Cells[row, 8]);
                    DateTime? endDate = GetExcelDate(ws.Cells[row, 9]);

                    // Đọc giá trị ở cột 10 (cột J) - Cột Task phụ thuộc
                    string depVal = ws.Cells[row, 10].Text.Trim();

                    ProcessRow(item, name, key, thucHien, pic, startDate, endDate, showReport, depVal,
                        rootProjectId, user, projectMap, taskMap, skippedItems);
                }
            }
        }
        private void ProcessRow(string item, string name, string key, int thucHien,
                                string pic, DateTime? startDate, DateTime? endDate, string showReport, string depVal,
                                long rootProjectId, string user,
                                Dictionary<string, long> projectMap,
                                Dictionary<string, long> taskMap,
                                HashSet<string> skippedItems)
        {
            // ===== PROJECT =====
            if (key == "P")
            {
                if (IsParentSkipped(item, skippedItems))
                {
                    return;
                }
                if (thucHien == 1)
                {
                    DateTime startVal = startDate ?? DateTime.Now;
                    DateTime endVal = endDate ?? DateTime.Now.AddDays(7);
                    var project = new Project
                    {
                        Name = name,
                        CreateBy = user,
                        CreateDate = DateTime.Now,
                        StartDate = startVal,
                        EndDate = endVal,
                        TypeP = "KD",
                        IDPar = rootProjectId
                    };

                    db.Projects.Add(project);
                    db.SaveChanges();

                    projectMap[item] = project.ID;
                }
                else
                {
                    skippedItems.Add(item);
                }
                return;
            }

            // ===== TASK =====
            if (key == "" || key == "K")
            {
                if (IsParentSkipped(item, skippedItems))
                {
                    return;
                }

                if (thucHien == 0)
                {
                    skippedItems.Add(item);
                    return;
                }

                long projectId = FindNearestProject(item, projectMap, skippedItems, rootProjectId);

                var task = new Task
                {
                    Subject = name,
                    IDPro = rootProjectId,
                    IDKey = projectId,
                    Owner = pic,
                    StartDate = startDate,
                    Deadline = endDate ?? DateTime.Now.AddDays(7),
                    CreateDate = DateTime.Now,
                    CreateBy = user,
                    ShowReport = showReport,
                    LinkType = key == "" ? "KDT" : "KDK",
                };

                // Ánh xạ task phụ thuộc dựa trên số thứ tự Item trong Excel (ví dụ "1.1")
                if (!string.IsNullOrWhiteSpace(depVal) && taskMap.ContainsKey(depVal))
                {
                    task.IDDep = taskMap[depVal];
                }

                string parentKey = GetParentKey(item);

                if (parentKey != null &&
                    taskMap.ContainsKey(parentKey) &&
                    !skippedItems.Contains(parentKey))
                {
                    task.IDPar = taskMap[parentKey];
                }

                db.Tasks.Add(task);
                db.SaveChanges();

                taskMap[item] = task.ID;
            }
        }
        public bool IsParentSkipped(string item, HashSet<string> skippedItems)
        {
            return skippedItems.Any(skip => item.StartsWith(skip + "."));
        }
        public bool CompleteTask(Task task, HttpPostedFileBase fileName2, string note, string user)
        {
            var model = db.Tasks.Find(task.ID);

            bool hasCrud = false;
            if (model.IDPro.HasValue)
            {
                var project = db.Projects.Find(model.IDPro.Value);
                if (project != null)
                {
                    if (project.CreateBy == user) hasCrud = true;
                    else
                    {
                        var mem = db.ProjectMembers.FirstOrDefault(x => x.IDPro == project.ID && x.IDUse == user);
                        if (mem != null && mem.Write == true) hasCrud = true;
                    }
                }
            }

            bool isOwner = user == task.Owner;

            if (!hasCrud && !isOwner) return false;

     

            if (model.IDDep != null)
            {
                var dep = db.Tasks.Find(model.IDDep);
                if (dep != null && !dep.Finish)
                {
                    if (model.Finish) return false;
                }
            }

            string folder = "~/Data/ProjectKD";
            string fileName = SaveUploadedFile(fileName2, folder);
            if (!string.IsNullOrEmpty(fileName))
                model.File2 = $"{folder.Replace("~", "")}/{fileName}";

            // Force mutual exclusivity: only one status can be true at a time
            if (task.Canceled)
            {
                model.Canceled = true;
                model.Finish = false;
                model.Paused = false;
                model.Refuse = false;
            }
            else if (task.Refuse)
            {
                model.Canceled = false;
                model.Finish = false;
                model.Paused = false;
                model.Refuse = true;
            }
            else if (task.Finish)
            {
                model.Canceled = false;
                model.Finish = true;
                model.Paused = false;
                model.Refuse = false;
                
                model.Rate = 100;
                if (model.FinishDate == null)
                    model.FinishDate = DateTime.Now;
            }
            else if (task.Paused)
            {
                model.Canceled = false;
                model.Finish = false;
                model.Paused = true;
                model.Refuse = false;
            }
            else
            {
                // Return to Open/Processing if none are checked
                model.Canceled = false;
                model.Finish = false;
                model.Paused = false;
                model.Refuse = false;
            }

            model.Imqualified = task.Imqualified;
            model.Review = task.Review;
            model.Note = note;

            db.SaveChanges();
            return true;
        }
        private long FindNearestProject(string item, Dictionary<string, long> projectMap, HashSet<string> skippedItems, long rootProjectId)
        {
            string currentKey = item;

            while (currentKey.Contains(".") || currentKey.Contains(","))
            {
                currentKey = GetParentKey(currentKey);

                if (projectMap.ContainsKey(currentKey))
                {
                    return projectMap[currentKey];
                }

                if (skippedItems.Contains(currentKey))
                {
                    break;
                }
            }

            return rootProjectId;
        }
        private string GetParentKey(string item)
        {

            int index = item.LastIndexOfAny(new char[] { '.', ',' });
            if (index == -1) return null;

            return item.Substring(0, index);
        }
        private DateTime? GetExcelDate(ExcelRange cell)
        {
            if (cell.Value == null)
                return null;

            // Nếu giá trị trả về là kiểu DateTime sẵn trong EPPlus
            if (cell.Value is DateTime dt)
                return dt;

            // Nếu là kiểu số (OA Date trong Excel)
            if (cell.Value is double d)
            {
                try
                {
                    return DateTime.FromOADate(d);
                }
                catch
                {
                    // Bỏ qua và thử parse chuỗi văn bản
                }
            }

            string text = cell.Text?.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                text = cell.Value?.ToString()?.Trim();
            }

            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Hỗ trợ định dạng d/M/yyyy và các định dạng ngày phổ biến khác
            string[] formats = { 
                "d/M/yyyy", "dd/MM/yyyy", 
                "d/m/yyyy", "dd/mm/yyyy",
                "d/M/yyyy H:mm:ss", "d/M/yyyy HH:mm:ss", 
                "dd/MM/yyyy H:mm:ss", "dd/MM/yyyy HH:mm:ss",
                "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" 
            };

            if (DateTime.TryParseExact(text, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsedDate))
            {
                return parsedDate;
            }

            if (DateTime.TryParse(text, out parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

        private DateTime? ParseDate(string val)
        {
            if (DateTime.TryParse(val, out var d))
                return d;
            return null;
        }
        public IEnumerable<ProjectList> ListAllPagingKD(string searchString, int? status, int page, int pageSize, string user, int? year = null, int? month = null, bool viewAll = true, string listProject = null)
        {

            var query = (from a in db.Projects.Where(x => x.IDPar == 0 && x.TypeP == "KD")
                         join b in db.Users
                             on a.CreateBy equals b.Username
                          
                         select new ProjectList
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             EndDate = a.EndDate,
                             Name = a.Name,
                             StartDate = a.StartDate,
                             Status = a.Status,
                             Customer = a.Customer,

                         });

            if (!viewAll)
            {
                // Lọc phía Server: chỉ lấy những dự án mà người dùng tạo hoặc là thành viên dự án
                query = query.Where(x => x.CreateBy == user || db.ProjectMembers.Any(pm => pm.IDPro == x.ID && pm.IDUse == user));
            };
            if (!string.IsNullOrEmpty(listProject))
            {
                var ids = listProject.Split(',')
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Select(long.Parse)
                    .ToList();
                query = query.Where(x => ids.Contains(x.ID));
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.Name.Contains(searchString) || x.Customer.Contains(searchString));
            }

            if (year.HasValue && year.Value > 0)
            {
                query = query.Where(x => x.StartDate.Year == year.Value);
                if (month.HasValue && month.Value > 0)
                {
                    query = query.Where(x => x.StartDate.Month == month.Value);
                }
            }

            var projects = query.OrderByDescending(x => x.ID).ToList();

            var projectIdsNullable = projects.Select(x => (long?)x.ID).ToList();
            var tasks = db.Tasks.Where(x => projectIdsNullable.Contains(x.IDPro) && x.Finish == false && x.Canceled == false).ToList();

            foreach (var p in projects)
            {
                if (p.Status == 1) p.ProgressStatus = "Completed";
                else if (p.Status == 4) p.ProgressStatus = "On hold";
                else if (p.Status == 3) p.ProgressStatus = "Canceled";
                else
                {
                    if (DateTime.Now > p.EndDate)
                    {
                        p.ProgressStatus = "Late";
                    }
                    else
                    {
                        var pTasks = tasks.Where(x => x.IDPro == p.ID).ToList();
                        bool isAtRisk = false;
                        
                        var delayedTasks = pTasks.Where(x => DateTime.Now > x.Deadline).ToList();
                        if (delayedTasks.Any(x => x.LinkType == "KDK" || (x.IDKey != null && x.IDKey > 0)))
                        {
                            isAtRisk = true;
                        }
                        else if (pTasks.Count > 0)
                        {
                            var maxDeadlineTask = pTasks.OrderByDescending(x => x.Deadline).FirstOrDefault();
                            if (maxDeadlineTask != null && DateTime.Now > maxDeadlineTask.Deadline)
                            {
                                isAtRisk = true;
                            }
                        }

                        if (isAtRisk)
                        {
                            p.ProgressStatus = "At Risk";
                        }
                        else
                        {
                            p.ProgressStatus = "In Progress";
                        }
                    }
                }
            }

            if (status.HasValue)
            {
                if (status.Value == 0) projects = projects.Where(x => x.ProgressStatus == "In Progress").ToList();
                else if (status.Value == 1) projects = projects.Where(x => x.ProgressStatus == "Completed").ToList();
                else if (status.Value == 2) projects = projects.Where(x => x.ProgressStatus == "Late").ToList();
                else if (status.Value == 3) projects = projects.Where(x => x.ProgressStatus == "Canceled").ToList();
                else if (status.Value == 4) projects = projects.Where(x => x.ProgressStatus == "On hold").ToList();
                else if (status.Value == 5) projects = projects.Where(x => x.ProgressStatus == "At Risk").ToList();
            }

            return projects.ToPagedList(page, pageSize);
        }
        public bool CreateProjectK(ProjectKey projectKey,string user )
        {
            var project = new Project()
            {
                CreateBy = user,
                CreateDate = DateTime.Now,
                Name = projectKey.TaskName,
                StartDate = projectKey.StartDate ?? DateTime.Now,
                EndDate = projectKey.EndDate ?? DateTime.Now.AddDays(7),
                IDPar = projectKey.IDPar ?? 0,
                TypeP = "KD"
            };
            db.Projects.Add(project);
            db.SaveChanges();
            return true;
        }
        public bool DeleteKeyPro(long id)
        {
            var model = db.Projects.Find(id);
            if (model != null)
            {
                var task = db.Tasks.Where(x=>x.IDKey == id).ToList();
                if(task.Count > 0)
                {
                    db.Tasks.RemoveRange(task);
                }
                db.Projects.Remove(model);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public long CreateProjectKD(Project item, string username)
        {
            try
            {
                item.CreateDate = DateTime.Now;
                item.CreateBy = username;
                item.Status = 0;
                item.TypeP = "KD";
                db.Projects.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch
            {
                return 0;
            }
        }
        /// <summary>
        /// Lấy danh sách khách hàng duy nhất trong các dự án KD
        /// </summary>
        public List<string> ListProjectCustomersKD()
        {
            return db.Projects
                .AsNoTracking()
                .Where(x => x.TypeP == "KD" && x.IDPar == 0 && x.Customer != null && x.Customer != "")
                .Select(x => x.Customer)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        /// <summary>
        /// Lấy danh sách người tạo duy nhất trong các dự án KD
        /// </summary>
        public List<Dropdownlist2> ListProjectCreatorsKD()
        {
            return (from p in db.Projects.Where(x => x.TypeP == "KD" && x.IDPar == 0 && x.CreateBy != null && x.CreateBy != "")
                    join u in db.Users on p.CreateBy equals u.Username
                    select new Dropdownlist2
                    {
                        ID = u.Username,
                        Name = u.FullName
                    })
                    .AsNoTracking()
                    .Distinct()
                    .OrderBy(x => x.Name)
                    .ToList();
        }
        public DashboardDto GetDashboard(int? year, int? month, string customer = null, string creator = null)
        {
            var query = db.Projects.AsNoTracking().Where(x => x.TypeP == "KD" && x.IDPar == 0);

            // filter theo thời gian
            if (year.HasValue)
            {
                query = query.Where(x => x.StartDate.Year == year.Value);

                if (month.HasValue && month.Value > 0)
                {
                    query = query.Where(x => x.StartDate.Month == month.Value);
                }
            }

            // Lọc theo khách hàng
            if (!string.IsNullOrEmpty(customer))
            {
                query = query.Where(x => x.Customer == customer);
            }

            // Lọc theo người tạo dự án
            if (!string.IsNullOrEmpty(creator))
            {
                query = query.Where(x => x.CreateBy == creator);
            }

            var projects = query.ToList();

            var result = new DashboardDto();

            // ===== KPI =====
            result.Tong = projects.Count;
            result.HoanThanh = projects.Count(x => x.Status == 1);
            result.Hold = projects.Count(x => x.Status == 4);

            int delayCount = 0;
            int atRiskCount = 0;
            int inProgressCount = 0;

            var projectIdsNullable = projects.Select(x => (long?)x.ID).ToList();
            var tasks = db.Tasks.Where(x => projectIdsNullable.Contains(x.IDPro) && x.Finish == false && x.Canceled == false).ToList();

            foreach (var p in projects)
            {
                if (p.Status == 1 || p.Status == 4 || p.Status == 3) continue;

                if (DateTime.Now > p.EndDate)
                {
                    delayCount++;
                }
                else
                {
                    var pTasks = tasks.Where(x => x.IDPro == p.ID).ToList();
                    bool isAtRisk = false;
                    
                    var delayedTasks = pTasks.Where(x => DateTime.Now > x.Deadline).ToList();
                    if (delayedTasks.Any(x => x.LinkType == "KDK" || (x.IDKey != null && x.IDKey > 0)))
                    {
                        isAtRisk = true;
                    }
                    else if (pTasks.Count > 0)
                    {
                        var maxDeadlineTask = pTasks.OrderByDescending(x => x.Deadline).FirstOrDefault();
                        if (maxDeadlineTask != null && DateTime.Now > maxDeadlineTask.Deadline)
                        {
                            isAtRisk = true;
                        }
                    }

                    if (isAtRisk)
                    {
                        atRiskCount++;
                    }
                    else
                    {
                        inProgressCount++;
                    }
                }
            }

            result.DangThucHien = inProgressCount;
            result.Delay = delayCount;
            result.AtRisk = atRiskCount;

            // ===== Mold =====
            result.TotalMold = projects.Sum(x => x.TotalMold );
            result.MoldDone = projects.Where(x=>x.Status == 1).Sum(x => x.TotalMold);
            result.MoldDoing = result.TotalMold - result.MoldDone;

            // ===== Part =====
            result.TotalPart = projects.Sum(x => x.TotalPart);
            result.PartDone = projects.Where(x => x.Status == 1).Sum(x => x.TotalPart);
            result.PartDoing = result.TotalPart - result.PartDone;

            // ===== PIC (Task) =====
            var projectIds = projects.Select(x => x.ID).ToList();

            result.PICs = (from t in db.Tasks
                           join u in db.Users on t.Owner equals u.Username
                           join p in db.Personals on u.CodeID equals p.ID
                           join pg in db.PersonalGroups on p.GroupID equals pg.ID 
                           where projectIds.Contains(t.IDPro.Value)
                           group t by new { t.Owner, pg.Name } into g
                           select new PICDto
                           {
                               PIC = g.Key.Owner,
                               Department = g.Key.Name,
                               TotalTask = g.Count()
                           })
               .ToList();

            return result;
        }
        public List<Task> ListTaskProKD()
        {
            var tasks = db.Tasks.Where(x =>!string.IsNullOrEmpty(x.ShowReport));
            return tasks.ToList();
        }
        public List<Project> ListProKD()
        {
            var projects = db.Projects.Where(x => x.TypeP == "KD" && x.IDPar == 0);
            return projects.ToList();
        }

        public List<Project> ListProjectWBS(string userName)
        {
            return db.Projects.Where(x => x.TypeP == "KD" && (x.IDPar == 0 || x.IDPar == null) && x.CreateBy == userName).ToList();
        }
        public List<ProjectReportVM> ReportKD2(List<Project> listProject, List<Task> listTask)
        {
            // Helper function to get progress date:
            // - If the task is in-process (Finish = false): use planning time (Deadline)
            // - If the task is completed (Finish = true): use actual time (FinishDate when PIC/Lead clicked Done)
            Func<Task, DateTime?> getTaskDate = (t) =>
            {
                if (t == null) return null;
                return t.Finish ? (t.FinishDate ?? t.Deadline) : t.Deadline;
            };

            var report = listProject.Select(p =>
            {
                var pt = listTask.Where(x => x.IDPro == p.ID).ToList();

                return new ProjectReportVM
                {
                    ID = p.ID,
                    Customer = p.Customer,
                    ProjectName = p.Name,
                    ProjectLead = p.CreateBy,
                    MoldCount = p.TotalMold,
                    PartCount = p.TotalPart,

                    KickOff = getTaskDate(pt.FirstOrDefault(x => NormalizeText(x.ShowReport) == NormalizeText("KICK-OFF"))),

                    DFMCAE = getTaskDate(pt.FirstOrDefault(x => NormalizeText(x.ShowReport) == NormalizeText("DFM"))),

                    CompleteMold = getTaskDate(pt.FirstOrDefault(x => NormalizeText(x.ShowReport) == NormalizeText("Hoàn thành khuôn"))),

                    T0 = getTaskDate(pt.FirstOrDefault(x => NormalizeText(x.ShowReport) == NormalizeText("T0"))),

                    SOP = getTaskDate(pt.FirstOrDefault(x => NormalizeText(x.ShowReport) == NormalizeText("SOP")))
                };
            }).ToList();
            return report;
        }
        public static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            string formD = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in formD)
            {
                if (Char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString()
                     .Normalize(NormalizationForm.FormC)
                     .ToLower()
                     .Trim();
        }
        /// <returns></returns>

        public List<ProjectTask> ListTask(long projectId)
        {
            var model = (from t in db.Tasks
                         join u in db.Users on t.Owner equals u.Username
                         join p in db.Tasks on t.IDPar equals p.ID into parentJoin
                         from p in parentJoin.DefaultIfEmpty()
                         where t.IDPro == projectId || p.IDPro == projectId

                         select new ProjectTask
                         {
                             ID = t.ID,
                             TaskName = t.Subject,
                             Assigned = u.Username,
                             StartDate = t.StartDate,
                             EndDate = t.Deadline,
                             IDPar = t.IDPar,
                             IsParent = t.IDPar == null
                         })
              .ToList()
              .OrderBy(x => x.IDPar ?? x.ID)
              .ThenBy(x => x.IDPar)
              .ThenBy(x => x.ID)
              .ToList();

            return model;
        }
        public List<Project> ListAll()
        {
            return db.Projects.ToList();
        }
        public List<Project> ListKey(long id)
        {
            return db.Projects.Where(x => x.IDPar == id).ToList();
        }
        public Project ViewDetail(long id)
        {
            return db.Projects.Find(id);
        }
        public IEnumerable<Dropdownlist5> ListforUser(string user)
        {
            var model = (from a in db.Projects
                         join b in db.ProjectMembers
                             on a.ID equals b.IDPro
                         where (b.IDUse == user && b.Write == true) || a.CreateBy == user
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.Name,
                         }).Distinct();
            return model.ToList();
        }
        public bool CheckUser4Project(string user, long idPro)
        {
            try
            {
                var temp01 = db.Projects.Find(idPro).CreateBy;
                if (user == temp01)
                {
                    return true;
                }
                else
                {
                    var temp02 = db.ProjectMembers.Find(idPro, user).IDPro;
                    if (temp02 > 0)
                    { return true; }
                    else
                    { return false; }
                }

            }
            catch
            {
                return false;
            }

        }
        public IEnumerable<Dropdownlist5> ListforUser1(string user)
        {
            var model = (from a in db.Projects
                         where a.CreateBy == user && a.IDPar == 0 && a.Status == 0
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.Code + " " + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist5> ListforUser2(string user)
        {
            var model = (from a in db.Projects
                         join b in db.ProjectMembers
                             on a.ID equals b.IDPro
                         where ((b.IDUse == user && b.Write == true) || a.TypeP == "SP") && a.Status == 0 && a.IDPar == 0
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.Code + " " + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Project> ListAllPaging(string searchString, int page, int pageSize, string user)
        {
            var temp = db.ProjectMembers.Where(x => x.IDUse == user).Select(x => x.IDPro);
            var model = db.Projects.Where(x => x.CreateBy == user || temp.Contains(x.ID)).Where(x => x.IDPar == 0);
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString));
            }
            model = model.OrderBy(x => x.CreateDate);
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ProjectList> ListAllPaging1(string searchString, int page, int pageSize, string user)
        {

            var temp = db.ProjectMembers.Where(x => x.IDUse == user).Select(x => x.IDPro);
            var model = (from a in db.Projects.Where(x => x.CreateBy == user || temp.Contains(x.ID)).Where(x => x.IDPar == 0 && x.TypeP != "SP")
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         select new ProjectList
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             EndDate = a.EndDate,
                             Name = a.Name,
                             StartDate = a.StartDate,
                             Status = a.Status,
                             Customer = a.Customer,

                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString == "status0")
                { model = model.Where(x => x.Status == 0); }
                else
                {
                    if (searchString == "status1")
                    {
                        model = model.Where(x => x.Status == 1);
                    }
                    else
                    {
                        if (searchString == "status2")
                        {
                            model = model.Where(x => x.Status == 2);
                        }
                        else
                        {
                            if (searchString == "status3")
                            {
                                model = model.Where(x => x.Status == 3);
                            }
                            else
                            {
                                model = model.Where(x => x.Name.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Customer.Contains(searchString));
                            }

                        }

                    }

                }
            }
            else
            { model = model.Where(x => x.Status != 3 && x.Status != 1); }
            model = model.OrderBy(x => x.ID);
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ProjectList> ListAllPagingSP(string searchString, int page, int pageSize)
        {
            var model = (from p in db.Projects.Where(x => x.IDPar == 0)
                         join c in db.CRMCustomers
                             on p.IDCus equals c.ID
                         where p.IDPar == 0 && p.IDCus != null && p.TypeP == "SP"
                         orderby p.CreateDate descending
                         select new ProjectList
                         {
                             ID = p.ID,
                             CreateBy = p.CreateBy,
                             EndDate = p.EndDate,
                             Name = p.Name,
                             StartDate = p.StartDate,
                             Status = p.Status,
                             Customer = c.Name,
                             ProCode = p.Code,
                             ListItem = db.ProjectProducts.Where(pp => pp.IDPro == p.Code).Select(pp => pp.IDItem).ToList()
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Customer.Contains(searchString) || x.ListItem.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ProjectList> ListAllPaging2(string searchString, int page, int pageSize)
        {
            var model = (from a in db.Projects.Where(x => x.Published == 1 && x.IDPar == 0)
                         select new ProjectList
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             EndDate = a.EndDate,
                             Name = a.Name,
                             StartDate = a.StartDate,
                             Status = a.Status,
                             Customer = a.Customer,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString == "status0")
                { model = model.Where(x => x.Status == 0); }
                else
                {
                    if (searchString == "status1")
                    {
                        model = model.Where(x => x.Status == 1);
                    }
                    else
                    {
                        if (searchString == "status2")
                        {
                            model = model.Where(x => x.Status == 2);
                        }
                        else
                        {
                            if (searchString == "status3")
                            {
                                model = model.Where(x => x.Status == 3);
                            }
                            else
                            {
                                model = model.Where(x => x.Name.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Customer.Contains(searchString));
                            }

                        }

                    }

                }
            }
            else
            { model = model.Where(x => x.Status != 3 && x.Status != 1); }
            model = model.OrderBy(x => x.ID);
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Project> ListinProject(long id)
        {
            var model = db.Projects.Where(x => x.IDPar == id).ToList();
            return model;
        }
        public IEnumerable<Dropdownlist2> ListUserOnline()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         join u in db.Users
                            on a.ID equals u.CodeID
                         where a.Status == true
                         orderby a.GroupID
                         select new Dropdownlist2
                         {
                             ID = u.Username,
                             Name = a.Name + "-" + b.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListTaskPro(long idPor, long id)
        {
            var model = (from t in db.Tasks
                         join p in db.Tasks
                             on t.IDPar equals p.ID into parentJoin
                         from p in parentJoin.DefaultIfEmpty()

                         where
                             (
                                 (t.IDPro != null && t.IDPro.Value == idPor) // task cha
                                 ||
                                 (p != null && p.IDPar.Value == idPor) // task con
                             )
                             && t.ID != id
                             && !string.IsNullOrEmpty(t.Subject)

                         select new Dropdownlist2
                         {
                             ID = t.ID.ToString(),
                             Name = t.Subject,
                         }).ToList();
            return model.ToList();
        }

        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/ProjectKD")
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

        /// <summary>
        /// Tìm kiếm các dự án gốc mà người dùng tạo hoặc là thành viên trong nhóm
        /// </summary>
        public List<Dropdownlist5> SearchProjectsForUser(string user, string queryText)
        {
            var query = db.Projects.AsNoTracking().Where(x => x.IDPar == 0);

            query = query.Where(x => x.CreateBy == user || db.ProjectMembers.Any(pm => pm.IDPro == x.ID && pm.IDUse == user));

            if (!string.IsNullOrEmpty(queryText))
            {
                query = query.Where(x => x.Name.Contains(queryText) || x.Code.Contains(queryText));
            }

            var result = query.OrderByDescending(x => x.ID)
                              .Take(30)
                              .Select(x => new Dropdownlist5
                              {
                                  ID = x.ID,
                                  Name = (x.Code != null && x.Code != "") ? (x.Code + " - " + x.Name) : x.Name
                              })
                              .ToList();

            return result;
        }
    }
}
