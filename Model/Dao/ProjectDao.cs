using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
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

                bool isCreator = user == task.CreateBy;
                bool isOwner = user == task.Owner;

                if (!isCreator && !isOwner) return false;

                switch (field)
                {
                    case "TaskName":
                        if (isCreator)
                            task.Subject = value;
                        break;

                    case "Owner":
                        if (isCreator)
                            task.Owner = value;
                        break;

                    case "StartDate":
                        if (!string.IsNullOrEmpty(value))
                        {
                            task.StartDate = DateTime.Parse(value);
                        }
                        break;

                    case "Deadline":
                        if (isCreator)
                        {
                            if (!string.IsNullOrEmpty(value))
                            {
                                task.Deadline = DateTime.Parse(value);
                            }
                        }
                        break;

                    case "Note":
                        if (isOwner)
                            task.Note = value;
                        break;
                }

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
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
                task = item;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DependTask(long id, long taskCode)
        {
            try
            {
                var task = db.Tasks.Find(id);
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
                    string start = ws.Cells[row, 8].Text.Trim();
                    string end = ws.Cells[row, 9].Text.Trim();

                    ProcessRow(item, name, key, thucHien, pic, start, end, showReport,
                        rootProjectId, user, projectMap, taskMap, skippedItems);
                }
            }
        }
        private void ProcessRow(string item, string name, string key, int thucHien,
                                string pic, string start, string end,string showReport,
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
                    DateTime startDate = string.IsNullOrWhiteSpace(start)
                        ? DateTime.Now
                        : DateTime.Parse(start);

                    DateTime endDate = string.IsNullOrWhiteSpace(end)
                        ? DateTime.Now.AddDays(7)
                        : DateTime.Parse(end);
                    var project = new Project
                    {
                        Name = name,
                        CreateBy = user,
                        CreateDate = DateTime.Now,
                        StartDate = startDate,
                        EndDate = endDate,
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
            if (key == "T" || key == "K")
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
                    StartDate = ParseDate(start),
                    Deadline = ParseDate(end).Value,
                    CreateDate = DateTime.Now,
                    CreateBy = user,
                    ShowReport = showReport,
                    LinkType = key == "T" ? "KDT" : "KDK",
                };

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
        public bool CompleteTask(Task task, HttpPostedFileBase fileName2,string note)
        {
            var model = db.Tasks.Find(task.ID);
            if (model.IDDep != null)
            {
                var dep = db.Tasks.Find(model.IDDep);
                if (!dep.Finish)
                {
                    return false;
                }
            }
            string folder = "~/Data/ProjectKD";

            string fileName = SaveUploadedFile(fileName2, folder);
            if (!string.IsNullOrEmpty(fileName))
                model.File2 = $"{folder.Replace("~", "")}/{fileName}";
            model.Rate = 100;
            model.Finish = true;
            model.FinishDate = DateTime.Now;
            model.Imqualified = 3;
            model.Note= note;
            model.Review = task.Review;
            model = task;
            db.SaveChanges();
            return true;
        }
        private long FindNearestProject(string item, Dictionary<string, long> projectMap, HashSet<string> skippedItems, long rootProjectId)
        {
            string currentKey = item;

            while (currentKey.Contains("."))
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
            int index = item.LastIndexOf('.');
            if (index == -1) return null;

            return item.Substring(0, index);
        }
        private DateTime? ParseDate(string val)
        {
            if (DateTime.TryParse(val, out var d))
                return d;
            return null;
        }
        public IEnumerable<ProjectList> ListAllPagingKD(string searchString, int page, int pageSize, string user)
        {

            var temp = db.ProjectMembers.Where(x => x.IDUse == user).Select(x => x.IDPro);
            var model = (from a in db.Projects.Where(x => x.CreateBy == user || temp.Contains(x.ID)).Where(x => x.IDPar == 0 && x.TypeP != "KD")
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
               
            }
           
            model = model.OrderBy(x => x.ID);
            return model.ToPagedList(page, pageSize);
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
    }
}
