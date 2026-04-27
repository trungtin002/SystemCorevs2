using Model.Code;
using Model.Dao;
using Model.EF;
using Model.View;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace PTE01.Controllers.TAM
{
    public class BOSController : BaseController
    {
        public ActionResult Index()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new BOSDao().ListAllPer(session.UserID).ToList();
            foreach (var item in model)
            {
                item.ContentID = new PersonalDao().ViewDetail(item.PerID).Image;
            }
            return View(model);
        }
        public ActionResult Index2(string searchString, DateTime? startDate, DateTime? endDate, int page = 1, int pageSize = 200, int status = 0)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (startDate == null)
            {
                startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }
            var model = new BOSDao().ListAllPaging1(searchString, page, pageSize, status, startDate.Value, endDate.Value);
            foreach (var item in model)
            {
                item.ContentID = new PersonalDao().ViewDetail(item.PerID).Image;
            }
            ViewBag.startDate = startDate;
            ViewBag.endDate = endDate;
            ViewBag.SearchString = searchString;
            ViewBag.status = status;
            return View(model);
        }
        public ActionResult Index3(long? depid,string typeid, DateTime? startDate, DateTime? endDate)
        {
            IEnumerable<BOSActionIndex3> detail = null;
            if (depid != null && String.IsNullOrEmpty(typeid) ==false && startDate != null && endDate !=null)
            {
                detail = new BOSDao().Index3(depid.Value, typeid, startDate.Value, endDate.Value);
            }
            ViewBag.deplist = new BOSDeptDao().ListAllGanted();
            ViewBag.startDate = startDate;
            ViewBag.endDate = endDate;
            ViewBag.depid = depid;
            ViewBag.typeid = typeid;
            ViewBag.detail = detail;
            return View();
        }
        public ActionResult DashBoard()
        {
            var BOS = new BOSDao();
            var rawData = BOS.GetDeptStats(); 

            ViewBag.Data5S = BOS.CalculateRateByType(rawData, "5S");
            ViewBag.DataQuality = BOS.CalculateRateByType(rawData, "QUALITY");
            ViewBag.DataSafety = BOS.CalculateRateByType(rawData, "SAFETY");
            ViewBag.S = BOS.GetPercentOK("5S");
            ViewBag.CountSafety = BOS.GetPercentOK("QUALITY");
            ViewBag.CountQuality = BOS.GetPercentOK("SAFETY");
            return View();
        }
        public ActionResult ViewByEmp(string searchString, DateTime? startDate, DateTime? endDate, int page = 1, int pageSize = 40, int status = 0)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            IEnumerable<BOS1> model = null;
            if (startDate == null)
            {
                startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }
            ViewBag.startDate = startDate;
            ViewBag.endDate = endDate;
            ViewBag.SearchString = searchString;
            ViewBag.status = status;
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                model = new BOSDao().ListAllPagingByEmp(searchString, page, pageSize, session.UserID, status, startDate.Value, endDate.Value);
                return View(model);
            //}
            //else
            //{
            //    return View(model);
            //}
        }
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName))
            {
                ViewBag.ListUser = new UserDao().ListAllUser().ToList();
                ViewBag.ListDept = new BOSDeptDao().ListAllGanted().ToList();
                ViewBag.ListContent = new BOSContentDao().ListAll("").Select(x => x.Type).Distinct().ToList();
                return View();
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }
        }
        [HttpPost]
        public ActionResult Create(BOS item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.ActionStatus = false;

            var type = item.ContentID;
            var pos = new BOSDeptDao().ViewDetail(item.DeptID).Name;
            //var task = new Task
            //{
            //    CreateBy = session.UserName,
            //    CreateDate = DateTime.Now,
            //    StartDate = DateTime.Now,
            //    Refuse = false,
            //    Finish = false,
            //    Canceled = false,
            //    Owner = item.PerID,
            //    LinkType = "BOS",
            //    Deadline = item.Deadline,
            //    Subject = "Chấm BOS tháng: " + item.Deadline.Month,
            //    Description = "BOS: " + type + ", khu vực: " + pos,
            //};
            item.PerID = new UserDao().ViewDetail(item.PerID).CodeID;
            //item.TaskID = new TaskDao().Insert1(task);
            new BOSDao().Insert(item);
            return RedirectToAction("Index", "BOS");
        }
        public ActionResult Import()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName))
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }
        }
        public ActionResult ReportEmp(string EmpID, string FacID, DateTime? startDate, DateTime? endDate) //Report nhan vien
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                if (startDate == null)
                {
                    startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                }
                var model = new List<BOSAction> { };
                ViewBag.startDate = startDate;
                ViewBag.endDate = endDate;
                ViewBag.EmpID = EmpID;
                ViewBag.FacID = FacID;
                ViewBag.ListAction = null;
                ViewBag.ListPer = new PersonalDao().ListAllUser();
                ViewBag.ListFac = new DropDownSys().Factory();
                if (!string.IsNullOrEmpty(EmpID))
                {
                    model = new BOSActionDao().GetListGradedByEmp(EmpID, FacID, startDate.Value, endDate.Value);
                    ViewBag.ListAction = model.GroupBy(g => g.ContentID)
                        .Select(g => new BOSActionReport
                        {
                            Count = g.Count(),
                            ScoreNG = g.Sum(x => x.PointNG),
                            ScoreOK = g.Sum(x => x.PointOK),
                            BOSID = g.FirstOrDefault().BOSID,
                            DeptID = g.FirstOrDefault().DeptID,
                            FacID = g.FirstOrDefault().FacID,
                            PerID = g.FirstOrDefault().PerID,
                            ContentID = g.FirstOrDefault().ContentID,
                            PerName = new PersonalDao().ViewDetail(g.FirstOrDefault().PerID).Name,
                            DeptName = new BOSDeptDao().ViewDetail(g.FirstOrDefault().DeptID).Name,
                            ContentName = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Description,
                            Type = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Type,
                        }).ToList();
                };
                return View();
            //}
            //else
            //{
            //    return RedirectToAction("Index", "BOS");
            //}
        }
        public ActionResult ReportDept(int? DeptID, string FacID, DateTime? startDate, DateTime? endDate) // Report bo phan di cham
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                if (startDate == null)
                {
                    startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                }
                ViewBag.startDate = startDate;
                ViewBag.endDate = endDate;
                ViewBag.DeptID = (DeptID == null) ? 0 : DeptID.Value;
                ViewBag.FacID = FacID;
                ViewBag.ListAction = null;
                ViewBag.ListDept = new BOSDeptDao().ListAllGanted().ToList();
                ViewBag.ListFac = new DropDownSys().Factory();
                if (DeptID != null)
                {
                    var model = new BOSActionDao().GetListGradedByDept(DeptID.Value, FacID, startDate.Value, endDate.Value);
                    ViewBag.ListAction = model.GroupBy(g => g.ContentID)
                        .Select(g => new BOSActionReport
                        {
                            Count = g.Count(),
                            ScoreNG = g.Sum(x => x.PointNG),
                            ScoreOK = g.Sum(x => x.PointOK),
                            BOSID = g.FirstOrDefault().BOSID,
                            DeptID = g.FirstOrDefault().DeptID,
                            FacID = g.FirstOrDefault().FacID,
                            PerID = g.FirstOrDefault().PerID,
                            ContentID = g.FirstOrDefault().ContentID,
                            PerName = new PersonalDao().ViewDetail(g.FirstOrDefault().PerID).Name,
                            DeptName = new BOSDeptDao().ViewDetail(g.FirstOrDefault().DeptID).Name,
                            ContentName = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Description,
                            Type = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Type,
                        }).ToList();
                }
                return View();
            //}
            //else
            //{
            //    return RedirectToAction("Index", "BOS");
            //}
        }
        public ActionResult ReportDeptTracking(int? DeptID, DateTime? startDate, DateTime? endDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                if (startDate == null)
                {
                    startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                }
                ViewBag.startDate = startDate;
                ViewBag.endDate = endDate;
                ViewBag.DeptID = (DeptID == null) ? 0 : DeptID.Value;
                ViewBag.ListAction = null;
                ViewBag.ListDept = new BOSDeptDao().ListAllGant().ToList();
                ViewBag.ListFac = new DropDownSys().Factory();
                if (DeptID != null)
                {
                    if (DeptID != 0)
                    {
                        ViewBag.ListAction = new BOSDao().ReportDeptTracking(DeptID.Value, startDate.Value, endDate.Value); // chỉnh lại ID
                    }
                    else
                    {
                        ViewBag.ListAction = new BOSDao().ReportDeptTracking(0, startDate.Value, endDate.Value);
                        ViewBag.ListAll = new BOSDao().ReportDeptTrackingAll(startDate.Value, endDate.Value);
                    }
                }
                return View();
            //}
            //else
            //{
            //    return RedirectToAction("Index", "BOS");
            //}
        }
        public ActionResult ReportContent(string FacID, int? DeptID, DateTime? startDate, DateTime? endDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                if (startDate == null)
                {
                    startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                }
                DeptID = (DeptID == null) ? 0 : DeptID.Value;
                ViewBag.DeptID = DeptID.Value;
                ViewBag.startDate = startDate;
                ViewBag.endDate = endDate;
                ViewBag.FacID = FacID;
                ViewBag.ListDept = new BOSDeptDao().ListAllGanted().ToList();
                ViewBag.ListFac = new DropDownSys().Factory();
                ViewBag.ListAction = new BOSActionDao().ReportContent(FacID, DeptID.Value, startDate.Value, endDate.Value);
                return View();
            //}
            //else
            //{
            //    return RedirectToAction("Index", "BOS");
            //}
        }
        public ActionResult ReportDeptGraded(int? DeptID, string FacID, DateTime? startDate, DateTime? endDate) //Report bo phan bi cham
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //if (new PermissionDao().CheckPermissionPRO("ViewRPBOS", session.UserName))
            //{
                if (startDate == null)
                {
                    startDate = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                }
                ViewBag.startDate = startDate;
                ViewBag.endDate = endDate;
                ViewBag.DeptID = (DeptID == null) ? 0 : DeptID.Value;
                ViewBag.FacID = FacID;
                ViewBag.ListAction = null;
                ViewBag.ListDept = new PersonalGroupDao().ListAll();
                ViewBag.ListFac = new DropDownSys().Factory();
                if (DeptID != null)
                {
                    var model = new List<BOSAction> { };
                    var ListEmp = new PersonalDao().ListByGroup(DeptID.Value);
                    foreach (var item in ListEmp)
                    {
                        model.AddRange(new BOSActionDao().GetListGradedByEmp(item.ID, FacID, startDate.Value, endDate.Value));
                    }
                    ViewBag.ListAction = model.GroupBy(g => g.ContentID)
                        .Select(g => new BOSActionReport
                        {
                            Count = g.Count(),
                            ScoreNG = g.Sum(x => x.PointNG),
                            ScoreOK = g.Sum(x => x.PointOK),
                            BOSID = g.FirstOrDefault().BOSID,
                            DeptID = g.FirstOrDefault().DeptID,
                            FacID = g.FirstOrDefault().FacID,
                            PerID = g.FirstOrDefault().PerID,
                            ContentID = g.FirstOrDefault().ContentID,
                            PerName = new PersonalDao().ViewDetail(g.FirstOrDefault().PerID).Name,
                            DeptName = new BOSDeptDao().ViewDetail(g.FirstOrDefault().DeptID).Name,
                            ContentName = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Description,
                            Type = new BOSContentDao().ViewDetail(g.FirstOrDefault().ContentID).Type,
                        }).ToList();
                }
                return View();
            //}
            //else
            //{
            //    return RedirectToAction("Index", "BOS");
            //}
        }
        public DataTable GetTable(string file, DateTime StartDate, int countWeek)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            int IndexRow = 0;
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["excelcon"].ConnectionString;
            con = String.Format(con, file, "yes");
            OleDbConnection excelcon = new OleDbConnection(con);
            excelcon.Open();
            DataTable exceldta = excelcon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            string excelsheetname = exceldta.Rows[0]["TABLE_NAME"].ToString();
            OleDbCommand selectcommand = new OleDbCommand("Select * from[" + excelsheetname + "]", excelcon);
            OleDbDataAdapter da = new OleDbDataAdapter(selectcommand);
            DataTable dt = new DataTable();
            da.Fill(dt);
            excelcon.Close();

            foreach (DataRow item in dt.Rows)
            {
                if (IndexRow > 3)
                {
                    string PerID = item[1].ToString();
                    string PerName = item[2].ToString();
                    string UserName = new UserDao().GetUserByCode(PerID);
                    if (item[3].ToString().ToUpper() == "X")
                    {
                        var temp = new BOS
                        {
                            CreateBy = session.UserName,
                            CreateDate = DateTime.Now,
                            PerID = PerID,
                            PerName = PerName,
                            ActionDate = null,
                            ActionStatus = false
                        };
                        var task = new Task
                        {
                            CreateBy = session.UserName,
                            CreateDate = DateTime.Now,
                            StartDate = DateTime.Now,
                            Refuse = false,
                            Finish = false,
                            Canceled = false,
                            Owner = UserName,
                            LinkType = "BOS",
                        };
                        for (var count = 0; count < countWeek; count++)
                        {
                            task.Deadline = StartDate.AddDays(count * 7 + 5);
                            task.Subject = "Chấm BOS tuần: " + (count + 1) + ", tháng: " + StartDate.Month;
                            task.Description = "Không cố định ngày, khu vực, BOS chấm";
                            //temp.TaskID = new TaskDao().Insert1(task);
                            temp.Deadline = StartDate.AddDays(count * 7 + 5).AddHours(23);
                            new BOSDao().Insert(temp);
                        }
                    }
                    else
                    {
                        for (int i = 5; i < item.ItemArray.Length; i++)
                        {
                            if (!string.IsNullOrEmpty(item[i].ToString()))
                            {
                                int week = (i - 4) / 15;
                                var type = GetType((i - 4) % 3);
                                int dept = int.Parse(item[i].ToString());
                                var pos = new BOSDeptDao().ViewDetail(dept).Name;
                                DateTime Deadline = StartDate.AddDays(((i - 4) / 3) + 2 * week);
                                var temp = new BOS
                                {
                                    CreateBy = session.UserName,
                                    CreateDate = DateTime.Now,
                                    Deadline = Deadline,
                                    DeptID = dept,
                                    PerID = PerID,
                                    PerName = PerName,
                                    TaskID = 0,
                                    ContentID = type,
                                    ActionDate = null,
                                    ActionStatus = false
                                };
                                //var task = new Task
                                //{
                                //    CreateBy = session.UserName,
                                //    CreateDate = DateTime.Now,
                                //    StartDate = DateTime.Now,
                                //    Refuse = false,
                                //    Finish = false,
                                //    Canceled = false,
                                //    Owner = UserName,
                                //    LinkType = "BOS",
                                //    Deadline = Deadline.AddHours(23),
                                //    Subject = "Chấm BOS định kỳ tháng: " + StartDate.Month + ". BOS: " + type + ", khu vực: " + pos,
                                //    Description = "BOS: " + type + ", khu vực: " + pos,
                                //};
                                //temp.TaskID = new TaskDao().Insert1(task);
                                new BOSDao().Insert(temp);
                            }
                        }
                    }
                }
                else
                {
                    IndexRow++;
                }
                var row = item;
            }
            return dt;
        }
        public string GetType(int type)
        {
            string temp = "";
            switch (type)
            {
                case 1:
                    temp = "5S";
                    break;
                case 2:
                    temp = "SAFETY";
                    break;
                case 0:
                    temp = "QUALITY";
                    break;
            }
            return temp;
        }
        [HttpPost]
        public string Upload(string baseData)
        {
            var Name = "";

            if (HttpContext.Request.Files.AllKeys.Any())
            {
                DateTime StartDate = DateTime.ParseExact(HttpContext.Request.Form["Date"], "MM/dd/yyyy",
                           System.Globalization.CultureInfo.InvariantCulture);
                int countWeek = int.Parse(HttpContext.Request.Form["countWeek"].ToString());
                for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                {
                    var file = HttpContext.Request.Files["files" + i];
                    if (file != null)
                    {
                        Name = Path.Combine(Server.MapPath("/App_Data/uploads/BOS"), DateTime.Now.ToString("yyyyMMddHHmmss") + file.FileName);
                        file.SaveAs(Name);

                    }
                }
                GetTable(Name, StartDate, countWeek);
            }
            return Name;
        }
        [HttpPost]
        public ActionResult CheckImport(string stringDate)
        {
            DateTime StartDate = DateTime.ParseExact(stringDate, "MM/dd/yyyy",
                                       System.Globalization.CultureInfo.InvariantCulture);
            //return Json(new SetLogDao().CheckLog("BOS", "StartDate:" + StartDate.ToString()));
            return Json(true);
        }
    }
}
