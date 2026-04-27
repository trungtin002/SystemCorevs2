using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.UI.WebControls;
using Model.EF;
using Model.View;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PagedList;

namespace Model.Dao
{
    public class BOSDao
    {
        DataAccess db = null;
        public BOSDao()
        {
            db = new DataAccess();
        }
        public BOS1 ViewDetail(long id)
        {
            var item = db.BOSs.Find(id);
            var item1 = new BOS1
            {
                ID = item.ID,
                ActionDate = item.ActionDate,
                ActionStatus = item.ActionStatus,
                ContentID = item.ContentID,
                CreateBy = item.CreateBy,
                CreateDate = item.CreateDate,
                Deadline = item.Deadline,
                DeptID = item.DeptID,
                PerID = item.PerID,
                PerName = item.PerName,
                TaskID = item.TaskID
            };
            item1.ContentName = (!string.IsNullOrEmpty(item.ContentID)) ? item.ContentID : "All";
            item1.DeptName = (item.DeptID != 0) ? new BOSDeptDao().ViewDetail(item.DeptID).Name : "All";
            return item1;
        }
        public long Insert(BOS item)
        {
            db.BOSs.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Accomplished(long id)
        {
            var item = db.BOSs.Find(id);
            item.Status = true;
            db.SaveChanges();
            return true;
        }
        public long UpdateGrant(long IDBOS)
        {
            var cate = db.BOSs.Find(IDBOS);
            cate.ActionDate = DateTime.Now;
            cate.ActionStatus = true;
            db.SaveChanges();
            return cate.TaskID;
        }
        public List<BOSAction> GetBOSActions(string type)
        {
            var now = DateTime.Now;
            return (from a in db.BOSActions
                    join b in db.BOSs on a.BOSID equals b.ID
                    join c in db.BOSContents on a.ContentID equals c.ID
                    where c.Type == type
                          && b.CreateDate.Month == now.Month
                          && b.CreateDate.Year == now.Year
                    select a).ToList();
        }
        public double GetPercentOK(string type)
        {
           
            var model = GetBOSActions(type);

            if (!model.Any()) return 0;

            double totalOK = model.Sum(x => x.PointOK);
            double totalNG = model.Sum(x => x.PointNG);
            double total = totalOK + totalNG;

            return total > 0 ? Math.Round((totalOK * 100) / total, 1) : 0;
        }
        public IEnumerable<BOSActionIndex3> Index3(long deptid, string typeid, DateTime startDate, DateTime endDate)
        {

            var model = (from a in db.BOSActions
                         join c in db.BOSContents
                          on a.ContentID equals c.ID
                         join d in db.BOSDepts
                         on a.DeptID equals d.ID
                         where a.DeptID==deptid && c.Type==typeid && startDate<=a.Date && a.Date<=endDate
                         orderby a.ID descending
                         select new BOSActionIndex3
                         {
                            BOSID = a.BOSID,
                            Date = a.Date,
                            DeptID = a.DeptID,
                            ContentID = a.ContentID,
                            CreateBy = a.CreateBy,
                            FacID = a.FacID,
                            ID = a.ID,
                            PerID = a.PerID,
                            Note =a.Note,
                            PointNG = a.PointNG,
                            PointOK = a.PointOK,
                            DeptName=d.Name,
                            ContentName=c.Description,
                            ContentType=c.Type,
                         });           
            return model.ToList();
        }
        public IEnumerable<BOS1> ListAllPaging1(string searchString, int page, int pageSize, int status, DateTime startDate, DateTime endDate)
        {
            IQueryable<BOS> model = db.BOSs.Where(x => x.Deadline >= startDate && x.Deadline <= endDate);

            if (status == 1)
            {
                model = model.Where(x => x.ActionStatus == true);
            }
            else if (status == 2)
            {
                model = model.Where(x => x.ActionStatus == false);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.PerName.Contains(searchString) || x.PerID.Contains(searchString));
            }
            var model1 = new List<BOS1> { };
            foreach (var item in model)
            {
                var bos1 = new BOS1
                {
                    ID = item.ID,
                    ActionDate = item.ActionDate,
                    ActionStatus = item.ActionStatus,
                    Deadline = item.Deadline,
                    DeptID = item.DeptID,
                    ContentID = item.ContentID,
                    CreateBy = item.CreateBy,
                    CreateDate = item.CreateDate,
                    PerID = item.PerID,
                    PerName = item.PerName,
                    TaskID = item.TaskID,
                    Status = item.Status
                };
                bos1.ContentName = (bos1.ContentID != "") ? bos1.ContentID : "All";
                bos1.DeptName = (bos1.DeptID != 0) ? new BOSDeptDao().ViewDetail(bos1.DeptID).Name : "All";
                model1.Add(bos1);
            }

            return model1.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public IEnumerable<BOS1> ListAllPer(string perID)
        {
            IQueryable<BOS> model = db.BOSs.Where(x => x.PerID==perID);           
            var model1 = new List<BOS1> { };
            foreach (var item in model)
            {
                var bos1 = new BOS1
                {
                    ID = item.ID,
                    ActionDate = item.ActionDate,
                    ActionStatus = item.ActionStatus,
                    Deadline = item.Deadline,
                    DeptID = item.DeptID,
                    ContentID = item.ContentID,
                    CreateBy = item.CreateBy,
                    CreateDate = item.CreateDate,
                    PerID = item.PerID,
                    PerName = item.PerName,
                    TaskID = item.TaskID,
                    Status = item.Status
                };
                bos1.ContentName = (bos1.ContentID != "") ? bos1.ContentID : "All";
                bos1.DeptName = (bos1.DeptID != 0) ? new BOSDeptDao().ViewDetail(bos1.DeptID).Name : "All";
                model1.Add(bos1);
            }

            return model1.OrderByDescending(x => x.Deadline).ToList();
        }
        public IEnumerable<BOS1> ListAllPagingByEmp(string searchString, int page, int pageSize, string UserID, int status, DateTime startDate, DateTime endDate)
        {
            IQueryable<BOS> model = db.BOSs.Where(x => x.PerID == UserID && x.Deadline >= startDate && x.Deadline <= endDate);
            if (status == 1)
            {
                model = model.Where(x => x.ActionStatus == true);
            }
            else if (status == 2)
            {
                model = model.Where(x => x.ActionStatus == false);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.PerName.Contains(searchString) || x.PerID.Contains(searchString));
            }
            var model1 = new List<BOS1> { };
            foreach (var item in model)
            {
                var bos1 = new BOS1
                {
                    ID = item.ID,
                    ActionDate = item.ActionDate,
                    ActionStatus = item.ActionStatus,
                    Deadline = item.Deadline,
                    DeptID = item.DeptID,
                    ContentID = item.ContentID,
                    CreateBy = item.CreateBy,
                    CreateDate = item.CreateDate,
                    PerID = item.PerID,
                    PerName = item.PerName,
                    TaskID = item.TaskID
                };
                bos1.ContentName = (bos1.ContentID != "") ? bos1.ContentID : "All";
                bos1.DeptName = (bos1.DeptID != 0) ? new BOSDeptDao().ViewDetail(bos1.DeptID).Name : "All";
                model1.Add(bos1);
            }

            return model1.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public List<BOS> GetListGradedByEmp(string EmpID, DateTime startDate, DateTime endDate)
        {
            var model = db.BOSs.Where(x => x.PerID == EmpID && x.Deadline >= startDate && x.Deadline <= endDate);
            return model.ToList();
        }
        public List<BOSTracking> ReportDeptTracking(long DeptID, DateTime startDate, DateTime endDate)
        {
            var ListBOS = new List<BOS> { };
            List<string> ListEmp = new List<string>();
            if (DeptID == 0)
            {
                ListBOS = db.BOSs.Where(x => x.Deadline >= startDate && x.Deadline <= endDate).ToList();
            }
            else if (DeptID == 14)
            {
                ListEmp = new BOSDeptDao().ViewDetail(DeptID).ListDept.Split(',').ToList();
            }
            else
            {
                var listDept = new BOSDeptDao().ViewDetail(DeptID).ListDept.Split(',').ToList();
                foreach (var dep in listDept)
                {
                    ListEmp.AddRange(new PersonalDao().ListByGroup(long.Parse(dep)).Select(x => x.ID).ToList());
                }
                var ListEmp1 = new BOSDeptDao().ViewDetail(14).ListDept.Split(',').ToList();
                foreach (var item in ListEmp1)
                {
                    if (ListEmp.Contains(item))
                    {
                        ListEmp.RemoveAt(ListEmp.IndexOf(item));
                    }
                }
            }

            foreach (var item in ListEmp)
            {
                ListBOS.AddRange(GetListGradedByEmp(item, startDate, endDate));
            }
            
            var model = ListBOS.GroupBy(x => string.IsNullOrEmpty(x.ContentID) ? "zMM" : x.ContentID).Select(item => new BOSTracking
            {
                Complete = item.Count(y => (y.Deadline >= y.ActionDate && y.ActionStatus == true) || y.Status == true),
                Late = item.Count(y => y.Deadline < y.ActionDate && y.ActionStatus == true),
                Count = item.Count(),
                ContentID = item.Key,
            }).ToList();

            return model.OrderBy(x => x.ContentID).ToList();
        }
        public List<BOSTrackingAll> ReportDeptTrackingAll(DateTime startDate , DateTime endDate)
        {
            var ListDept = new BOSDeptDao().ListAllGant();
            var model = new List<BOSTrackingAll> { };
            foreach (var item in ListDept)
            {
                var temp = ReportDeptTracking(item.ID, startDate, endDate);
                var itemall = new BOSTrackingAll { DeptID = item.ID, DeptName = item.Name };
                try
                {
                    var s5 = temp.Where(x => x.ContentID == "5S").FirstOrDefault();
                    itemall.action += s5.Late + s5.Complete;
                    itemall.total += s5.Count;
                    itemall.S5 = (s5.Late + s5.Complete) * 100 / s5.Count;
                }
                catch (Exception)
                { itemall.S5 = -1; }
                try
                {
                    var mm = temp.Where(x => x.ContentID == "zMM").FirstOrDefault();
                    itemall.action += mm.Late + mm.Complete;
                    itemall.total += mm.Count;
                    itemall.MM = (mm.Late + mm.Complete) * 100 / mm.Count;
                }
                catch (Exception)
                {
                    itemall.MM = -1;
                }
                try
                {
                    var s = temp.Where(x => x.ContentID == "SAFETY").FirstOrDefault();
                    itemall.action += s.Late + s.Complete;
                    itemall.total += s.Count;
                    itemall.SAFETY = (s.Late + s.Complete) * 100 / s.Count;
                }
                catch (Exception)
                {
                    itemall.SAFETY = -1;
                }
                try
                {
                    var q = temp.Where(x => x.ContentID == "QUALITY").FirstOrDefault();
                    itemall.action += q.Late + q.Complete;
                    itemall.total += q.Count;
                    itemall.QUALITY = (q.Late + q.Complete) * 100 / q.Count;
                }
                catch (Exception)
                {
                    itemall.QUALITY = -1;
                }
                model.Add(itemall);
            }
            return model;
        }
        public List<BOSDeptTracking> GetDeptStats()
        {
            var model = (from a in db.BOSActions
                         join c in db.BOSContents
                            on a.ContentID equals c.ID
                         join d in db.BOSDepts
                            on a.DeptID equals d.ID
                         join b in db.BOSs
                            on a.BOSID equals b.ID
                         where a.Date.Month == DateTime.Now.Month && a.Date.Year == DateTime.Now.Year
                         select new BOSDeptTracking
                         {
                             Id = a.ID,
                             DeptName = d.Name,
                             NG = a.PointNG,
                             OK = a.PointOK,
                             Type = c.Type

                         }).ToList();

            return model;
        }
        public List<DeptRate> CalculateRateByType(List<BOSDeptTracking> rawData, string typeName)
        {
            if (rawData == null || !rawData.Any()) return new List<DeptRate>();

            return rawData
                .Where(x => x.Type == typeName)
                .GroupBy(x => x.DeptName)
                .Select(g => {
                    double totalOK = g.Sum(s => s.OK );
                    double totalNG = g.Sum(s => s.NG );
                    double total = totalOK + totalNG;

                    return new DeptRate
                    {
                        DeptName = g.Key,
                        Percentage = total > 0 ? Math.Round(totalOK * 100 / total, 1) : 0
                    };
                })
                .ToList();
        }
    }
}
