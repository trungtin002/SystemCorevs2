using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.View;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;


namespace PTE01.Controllers
{
    public class TaskController : BaseController
    {
        //
        // GET: /Task/
        public void SetViewBag()
        {
            var dao = new UserDao();
            ViewBag.listUser = dao.ListAllUser2();
        }
        public ActionResult Index(string searchString, string status, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            // Danh sách tất cả Task Delay và Kết quả kô đạt
            var modelDelay = new TaskDao().ListAllDelay(session.UserName);
            foreach (var item in modelDelay)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }

            // Danh sách TOP 20 Task KO đạt sắp xếp mới hoàn thành nhất
            var modelNotGood = new TaskDao().ListTOPNotGood(session.UserName,20);
            foreach (var item in modelNotGood)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }

            // Danh sách TOP 20 Task Open sắp xếp gần đến deadline nhất
            var modelOpen = new TaskDao().ListTOPOpen(session.UserName, 20);
            foreach (var item in modelOpen)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }

            // Danh sách TOP 20 Task Done sắp xếp mới hoàn thành nhất
            var modelDone = new TaskDao().ListTOPDone(session.UserName, 20);
            foreach (var item in modelDone)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }

            // Danh sách TOP 20 Task được tìm kiếm theo chủ đề hoặc người tạo, người nhận hoặc tạm ngưng, hủy, từ chối sắp xếp từ mới đến cũ

            IEnumerable<TaskView1> model =null;
            if(String.IsNullOrEmpty(searchString) ==false || String.IsNullOrEmpty(status) == false)
            {
                model = new TaskDao().ListAllPaging2(searchString, status, page, pageSize, session.UserName);
                foreach (var item in model)
                {
                    item.ImageO = new UserDao().GetImage(item.Owner);
                    item.ImageC = new UserDao().GetImage(item.CreateBy);
                }
            }  

            ViewBag.listToDo = new TodoListDao().ListPersonal(session.UserName);
            ViewBag.itMe = session.UserName;
            ViewBag.lInferior = new UserDao().ListInferiorUser(session.UserName);
            ViewBag.Status = status;
            ViewBag.SearchString = searchString;
            ViewBag.modelDelay = modelDelay;
            ViewBag.modelNotGood = modelNotGood;
            ViewBag.modelOpen = modelOpen;
            ViewBag.modelDone = modelDone;

            return View(model);
        }
        public ActionResult Index4(string searchString, string status, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new TaskDao().ListAllPaging2(searchString,status, page, pageSize, session.UserName);
            foreach (var item in model)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }
            //  var codeID = new UserDao().ViewDetail(session.UserName).CodeID;
            //  var posID = new PersonalDao().ViewDetail(codeID).IDPosition;
            ViewBag.listToDo = new TodoListDao().ListPersonal(session.UserName);
            ViewBag.itMe = session.UserName;
            ViewBag.lInferior = new UserDao().ListInferiorUser(session.UserName);
            ViewBag.Status = status;
            return View(model);
        }
        public ActionResult IndexDDSFollowUp(string fac, string searchString, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new TaskDao().ListAllPagingDDS(fac, searchString, page, pageSize);
            foreach (var item in model)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }
            return View(model);
        }
        public ActionResult IndexDDSLineFollowUp(string searchString, string type, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new TaskDao().ListAllPagingDDSLines(searchString, type, page, pageSize, session.UserName);
            foreach (var item in model)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }
            var codeID = new UserDao().ViewDetail(session.UserName).CodeID;
            var posID = new PersonalDao().ViewDetail(codeID).IDPosition;
            ViewBag.itMe = session.UserName;
            ViewBag.lInferior = new UserDao().ListInferiorUser(session.UserName);
            return View(model);
        }
        public ActionResult Index3(string searchString, int page = 1, int pageSize = 50)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.modelX = new TaskDao().ListAllPagingSpec();
            return View();
        }
        public ActionResult Index2(string userName, string searchString, int page = 1, int pageSize = 50)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var lnhanvien = new UserDao().ListInferiorUser(session.UserName);
            bool check = false;
            ViewBag.userName = userName;
            foreach (var item in lnhanvien)
            {
                if (item.UserName == userName || userName == session.UserName)
                { check = true; }
            }
            if (check)
            {
                var model = new TaskDao().ListAllPaging(searchString, page, pageSize, userName);
                ViewBag.itMe = session.UserName;
                ViewBag.lInferior = lnhanvien;
                ViewBag.count1 = new TaskDao().SumOnline(userName);
                ViewBag.count2 = new TaskDao().SumDanger(userName);
                ViewBag.count3 = new TaskDao().SumSuccess(userName);
                ViewBag.count4 = new TaskDao().SumWarning(userName);
                ViewBag.count5 = new TaskDao().SumOnlineCreate(userName);
                ViewBag.count6 = new TaskDao().SumOnlineOwner(userName);
                return View(model);
            }
            else
            { return View(); }
        }
        public ActionResult Report(string username, string status, string ngay1, string ngay2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.username = username;
            ViewBag.ngay1 = ngay1;
            ViewBag.ngay2 = ngay2;
            ViewBag.status = status;
            var lnhanvien = new UserDao().ListInferiorUser(session.UserName);
            var model = new TaskDao().Report2(username, status, ngay1, ngay2);
            ViewBag.itMe = session.UserName;
            ViewBag.lInferior = lnhanvien;
            return View(model);


        }
        //public ActionResult Report2(long? idgroup , int? thang, int? nam)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var perInfo = new PersonalDao().ViewDetail(session.UserID);
        //    if (thang==null)
        //    { thang= DateTime.Today.Month; }
        //    if (nam == null)
        //    { nam = DateTime.Today.Year; }
        //    if (idgroup == null) { idgroup = perInfo.GroupID; }
        //    DateTime dauthang = Convert.ToDateTime(nam + "/" + thang + "/" + "01");
        //    DateTime cuoithang = Convert.ToDateTime(nam + "/" + thang + "/" + "01").AddMonths(1);
        //    List <Dropdownlist2> listgroup = new List<Dropdownlist2>();
        //    bool checkTBP = new PersonalGroupDao().CheckLevel234(session.UserID);
        //    if(checkTBP)
        //    {
        //        listgroup = new PersonalGroupDao().GetListLevel234(session.UserID);
        //        ViewBag.detail = new TaskFullBPView1().GetDetail1(idgroup.Value, dauthang, cuoithang);
        //    }   
        //    else
        //    {
        //        listgroup = new PersonalGroupDao().GetMyGroup(perInfo.GroupID);
        //        ViewBag.detail = new TaskFullBPView1().GetDetail3(session.UserID, dauthang, cuoithang);
        //    }    
        //    ViewBag.listgroup = listgroup;
        //    ViewBag.idgroup = idgroup;
        //    ViewBag.nam = nam;
        //    ViewBag.thang = thang;
        //    return View();
        //}
        public ActionResult Report3(string mabp, string status, string ngay1, string ngay2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            long idbp = Convert.ToInt64(mabp);
            ViewBag.mabp = mabp;
            if (idbp > 0)
            { ViewBag.tenbp = new PersonalGroupDao().ViewDetail(idbp).Name; }

            ViewBag.ngay1 = ngay1;
            ViewBag.ngay2 = ngay2;
            ViewBag.status = status;
            ViewBag.detail = new TaskFullBPView1().GetDetail(idbp, status, ngay1, ngay2);
            ViewBag.lDept = new PersonalGroupDao().ListMyBP(maNV);
            return View();


        }
        public ActionResult Report1(string username, string status, string ngay1, string ngay2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var infoUser = new UserDao().ViewDetail(username).FullName;
            ViewBag.infoUser = infoUser;
            ViewBag.ngay1 = ngay1;
            ViewBag.ngay2 = ngay2;
            ViewBag.status = status;
            var lnhanvien = new UserDao().ListInferiorUser(session.UserName);
            //bool check = false;
            //foreach (var item in lnhanvien)
            //{
            //    if (item.UserName == username || username == session.UserName)
            //    { check = true; }
            //}
            //if (check)
            //{
            var model = new TaskDao().Report2(username, status, ngay1, ngay2);
            return View(model);
            //}
            //else
            //{ return View(); }
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            Session["FOLDERPATH_SESSION"] = "TASK" + session.UserName;
            ViewBag.userN = session.UserName;
            ViewBag.nguoitao = session.UserName;
            SetViewBag();
            return View();
        }
        [HttpGet]
        public ActionResult CreateFromToDo(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            Session["FOLDERPATH_SESSION"] = "TASK" + session.UserName;
            ViewBag.todo = new TodoListDao().ViewDetail(id);
            ViewBag.userN = session.UserName;
            ViewBag.nguoitao = session.UserName;
            SetViewBag();
            return View();
        }
        [HttpGet]
        public ActionResult Create2()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            Session["FOLDERPATH_SESSION"] = "TASK" + session.UserName;
            ViewBag.userN = session.UserName;
            ViewBag.nguoitao = session.UserName;
            SetViewBag();
            return View();
        }
        [HttpPost]
        public ActionResult Create(Task item)
        {
            try
            {
                CreateFullTask(item);
            }
            catch { }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult CreateFromToDo(Task item)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                CreateFullTask(item);
                new TodoListDao().Hidden(item.LinkID.Value, session.UserName, 1);
            }
            catch { }
            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpPost]
        public ActionResult CreateFastToDo(string Name, string Description)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var Task = new TodoList
            {
                Name = Name,               
                Description = Description,
                Status = true,
                Done = false,
                Important = false,
                CreateBy = session.UserName,
                CreateDate = DateTime.Now,
                EditBy = session.UserName,
                EditDate = DateTime.Now
            };
            new TodoListDao().Insert(Task);
            return Redirect(Session["CurrentLink"].ToString());
        }
        private void CreateFullTask(Task item)
        {
            DateTime homnay = DateTime.Now;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (item.StartDate == null)
            { item.StartDate = DateTime.Now; }
            else
            {
                if (item.StartDate.Value.Hour == 0 && item.StartDate.Value.Minute == 0)
                { item.StartDate = item.StartDate.Value.AddHours(8); }
            }
            if (item.Deadline < DateTime.Now)
            { item.Deadline = DateTime.Now.AddHours(-homnay.Hour).AddMinutes(-homnay.Minute).AddSeconds(-homnay.Second).AddDays(3).AddHours(8); }
            else
            {
                if (item.Deadline.Hour == 0 && item.Deadline.Minute == 0)
                { item.Deadline = item.Deadline.AddHours(8); }
            }
            var dao = new TaskDao();
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.Refuse = false;
            item.Finish = false;
            item.Canceled = false;
            if (item.LogDL == "0")
            { item.LogDL = null; }
            bool result1 = dao.Insert(item);
            if (result1)
            { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
           
            if (item.LogDL == "D30")
            {
                for (int i = 1; i <= 30; i++)
                {
                    item.StartDate = item.StartDate.Value.AddDays(1);
                    item.Deadline = item.Deadline.AddDays(1);
                    bool result = dao.Insert(item);
                    if (result)
                    { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                }
            }
            if (item.LogDL == "W04")
            {
                for (int i = 1; i <= 4; i++)
                {
                    item.StartDate = item.StartDate.Value.AddDays(7);
                    item.Deadline = item.Deadline.AddDays(7);
                    bool result = dao.Insert(item);
                    if (result)
                    { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                }
            }
            if (item.LogDL == "M12")
            {
                for (int i = 1; i <= 12; i++)
                {
                    item.StartDate = item.StartDate.Value.AddMonths(1);
                    item.Deadline = item.Deadline.AddMonths(1);
                    bool result = dao.Insert(item);
                    if (result)
                    { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                }
            }
        }
        [HttpPost]
        public ActionResult CreateFollowup(string linkid, string subject, string owner, string deadline)
        {
            DateTime homnay = DateTime.Now;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Task item = new Task();
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.LinkType = "DDS";

            item.LinkID = Convert.ToInt64(linkid);
            item.Subject = subject;
            item.Owner = owner;
            item.Deadline = Convert.ToDateTime(deadline);

            new TaskDao().InsertFollowUp(item);

            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpGet]
        public ActionResult CreateFast()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            return View();
        }
        [HttpPost]
        public ActionResult CreateFast(TaskFast1 a)
        {

            double timeaction = Convert.ToDouble(a.sophut);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Task item = new Task();
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.LinkType = "FAST";
            item.Subject = a.Subject;
            item.Tag = a.listTag;
            item.Owner = session.UserName; ;
            item.Deadline = a.Deadline;
            item.StartDate = item.Deadline.AddMinutes(-timeaction);
            item.FinishDate = item.Deadline.AddMinutes(-1);
            item.Rate = 100;
            item.Finish = true;
            item.Description = a.Description;
            new TaskDao().Insert(item);

            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpPost]
        public ActionResult AddTag(string name, string color)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new Tag { Color = color, Name = name, Status = true, UserName = session.UserName, Type = 3 };
            new TagDao().Insert(item);
            return Redirect(Session["CurrentLink"].ToString());
        }
        public ActionResult Edit(long id, string tab)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            Session["FOLDERPATH_SESSION"] = "TASK" + session.UserName;
            var item = new TaskDao().ViewDetail(id);
            bool nguoitao = false;
            bool nguoithuchien = false;
            if (session.UserName == item.CreateBy) { nguoitao = true; }
            if (session.UserName == item.Owner) { nguoithuchien = true; }
            ViewBag.creater = nguoitao;
            ViewBag.nguoithuchien = nguoithuchien;
            var listchild = new TaskDao().ListChildTask(id);
            foreach (var temp in listchild)
            {
                temp.ImageO = new UserDao().GetImage(temp.Owner);
                temp.ImageC = new UserDao().GetImage(temp.CreateBy);
            }
            ViewBag.listchild = listchild;
            ViewBag.tab = tab;
            ViewBag.socomment = new CommentAllDao().Count("Task", id.ToString());
            SetViewBag();
            return View(item);
        }
        public ActionResult Copy(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            var item = new TaskDao().ViewDetail(id);
            item.Finish = false;
            item.FinishDate = null;
            item.IDKey = null;
            item.IDPar = 0;
            item.IDPro = null;
            item.LogDL = "";
            item.Note = "";
            item.Owner = "";
            item.Rate = 0;
            item.Refuse = false;

            SetViewBag();
            return View(item);
        }

        [HttpPost]
        public ActionResult Edit(Task item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new TaskDao();
            var temp = new TaskDao().ViewDetail(item.ID);
            bool result = dao.Update(item, session.UserName);
            if (result)
            {
                if (session.UserName == temp.Owner)
                {
                    if (temp.Refuse == false && item.Refuse == true)
                    {
                        new NotificationDao().Insert(temp.CreateBy, "Nhiệm Vụ bị từ chối", "Bạn có nhiệm vụ bị từ chối với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                    }
                    if (temp.Finish == false && item.Finish == true)
                    {
                        new NotificationDao().Insert(temp.CreateBy, "Nhiệm Vụ đã hoàn thành", "Bạn có nhiệm vụ đã hoàn thành với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                    }
                }
                if (session.UserName == temp.CreateBy)
                {
                    if (temp.Canceled == false && item.Canceled == true)
                    {
                        new NotificationDao().Insert(temp.Owner, "Nhiệm Vụ bị hủy", "Bạn có nhiệm vụ bị hủy với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                    }
                    if (temp.Owner != item.Owner)
                    {
                        new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        new NotificationDao().Insert(temp.Owner, "Nhiệm Vụ bị hủy", "Bạn có nhiệm vụ bị hủy với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                    }
                    if (temp.Imqualified != item.Imqualified || temp.Review != item.Review)
                    {
                        new NotificationDao().Insert(temp.Owner, "Nhiệm Vụ được thay đổi Đánh giá kết quả", "Người tạo nhiệm vụ đã thay đổi đánh giá nhiệm vụ với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                    }
                }
            }

            if (temp.IDPro == null)
            { return Redirect(Session["CurrentLink"].ToString()); }
            else
            { return RedirectToAction("Edit", "Project", new { @id = temp.IDPro }); }


        }
        public ActionResult Edit2(long id)
        {
            //var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //var item = new TaskDao().ViewDetail(id);
            //bool nguoitao = false;
            //if (session.UserName == item.CreateBy) { nguoitao = true; }
            //ViewBag.creater = nguoitao;
            //SetViewBag();
            //return View(item);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "TASK" + session.UserName;
            var item = new TaskDao().ViewDetail(id);
            bool nguoitao = false;
            bool nguoithuchien = false;
            if (session.UserName == item.CreateBy) { nguoitao = true; }
            if (session.UserName == item.Owner) { nguoithuchien = true; }
            ViewBag.creater = nguoitao;
            ViewBag.nguoithuchien = nguoithuchien;
            SetViewBag();
            return View(item);
        }


        [HttpPost]
        public ActionResult Edit2(Task item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new TaskDao();
            var temp = new TaskDao().ViewDetail(item.ID);
            bool result = dao.Update(item, session.UserName);
            if (result)
            {
                if (session.UserName == temp.Owner)
                {
                    if (temp.Refuse == false && item.Refuse == true)
                    {
                        // Insert Notification
                        new NotificationDao().Insert(item.CreateBy, "Nhiệm Vụ bị từ chối", "Bạn có nhiệm vụ bị từ chối với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        // End Insert Notification

                        //var userT = new UserDao().GetInfoSendMailUser(temp.CreateBy);
                        //    var mail = new SendEmail();
                        //    mail.Send(temp.CreateBy,"system@pte.vn", userT.Email, "[SYSTEM PTE] NHIỆM VỤ", "Xin chào. anh / chị  " + userT.FullName + " -  Thành viên " + item.Owner + " từ chối nhiệm vụ có nội dung là:" + item.Subject + " (ghi chú: " + item.Note + ").Vui lòng truy cập vào http://system.pte.vn/Task/Edit/" + item.ID + " để xem xét");

                    }
                    if (temp.Finish == false && item.Finish == true)
                    {
                        // Insert Notification
                        new NotificationDao().Insert(item.CreateBy, "Nhiệm Vụ đã hoàn thành", "Bạn có nhiệm vụ đã hoàn thành với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        // End Insert Notification

                        //var userT = new UserDao().GetInfoSendMailUser(temp.CreateBy);
                        //    var mail = new SendEmail();
                        //    mail.Send(temp.CreateBy,"system@pte.vn", userT.Email, "[SYSTEM PTE] NHIỆM VỤ", "Xin chào. anh / chị  " + userT.FullName + " -  Thành viên " + item.Owner + " đã hoàn thành nhiệm vụ có nội dung là:" + item.Subject + " (ghi chú: " + item.Note + ").Vui lòng truy cập vào http://system.pte.vn/Task/Edit/" + item.ID + " để xem xét");

                    }
                }
                if (session.UserName == temp.CreateBy)
                {
                    if (temp.Canceled == false && item.Canceled == true)
                    {
                        // Insert Notification
                        new NotificationDao().Insert(item.Owner, "Nhiệm Vụ bị hủy", "Bạn có nhiệm vụ bị hủy với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        // End Insert Notification

                        //var userT = new UserDao().GetInfoSendMailUser(item.Owner);
                        //    var mail = new SendEmail();
                        //    mail.Send(item.Owner,"system@pte.vn", userT.Email, "[SYSTEM PTE] NHIỆM VỤ", "Xin chào. anh / chị  " + userT.FullName + " -  Thành viên " + temp.CreateBy + " đã hủy nhiệm vụ có nội dung là:" + item.Subject + " (ghi chú: " + item.Description + ").Vui lòng truy cập vào http://system.pte.vn/Task/Edit/" + item.ID + " để xem xét");

                    }
                    if (temp.Owner != item.Owner)
                    {
                        // Insert Notification
                        new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        // End Insert Notification
                        // Insert Notification
                        new NotificationDao().Insert(temp.Owner, "Nhiệm Vụ bị hủy", "Bạn có nhiệm vụ bị hủy với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                        // End Insert Notification

                        //var userT = new UserDao().GetInfoSendMailUser(item.Owner);
                        //var userH = new UserDao().GetInfoSendMailUser(temp.Owner);
                        //var mail = new SendEmail();

                        //mail.Send(item.Owner, "system@pte.vn", userT.Email, "[SYSTEM PTE] NHIỆM VỤ", "Xin chào. anh / chị  " + userT.FullName + " -  Thành viên " + temp.CreateBy + " tạo nhiệm vụ cho bạn có nội dung là:" + item.Subject + " (ghi chú: " + item.Description + ").Vui lòng truy cập vào http://system.pte.vn/Task/Edit/" + item.ID + " để xem xét");
                        //mail.Send(temp.Owner, "system@pte.vn", userH.Email, "[SYSTEM PTE] NHIỆM VỤ", "Xin chào. anh / chị  " + userH.FullName + " -  Thành viên " + temp.CreateBy + " đã hủy nhiệm vụ có nội dung là:" + item.Subject + " (ghi chú: " + item.Description + ").Vui lòng truy cập vào http://system.pte.vn/Task/Edit/" + item.ID + " để xem xét");

                    }
                }
            }
            return RedirectToAction("Edit", "Project", new { @id = temp.IDPro });
        }
        [HttpPost]
        public ActionResult UpdateDeadline(long id, string deadline, string lydo)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            new TaskDao().UpdateDeadline(id, deadline, lydo, session.UserName);
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult CreateCTask(long idpar, string subjectc, string ownerc, string startdatec, string deadlinec, string notec)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Task item = new Task();
            item.IDPar = idpar;
            item.Subject = subjectc;
            item.Owner = ownerc;
            DateTime homnay = DateTime.Now;
            try
            {
                item.StartDate = Convert.ToDateTime(startdatec);
                item.Deadline = Convert.ToDateTime(deadlinec);
            }
            catch { }

            if (item.StartDate == null)
            {
                item.StartDate = DateTime.Now;
            }
            else
            {
                if (item.StartDate.Value.Hour == 0 && item.StartDate.Value.Minute == 0)
                { item.StartDate = item.StartDate.Value.AddHours(8); }
            }
            if (item.Deadline < DateTime.Now)
            {
                item.Deadline = DateTime.Now.AddHours(-homnay.Hour).AddMinutes(-homnay.Minute).AddSeconds(-homnay.Second).AddDays(3).AddHours(8);
            }
            else
            {
                if (item.Deadline.Hour == 0 && item.Deadline.Minute == 0)
                { item.Deadline = item.Deadline.AddHours(8); }
            }
            item.Note = notec;
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.Refuse = false;
            item.Finish = false;
            item.Canceled = false;
            if (item.IDPar == null) { item.IDPar = 0; }
            bool result = new TaskDao().Insert(item);
            if (result)
            {
                new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
            }


            return RedirectToAction("Edit", "Task", new { @id = item.IDPar });

        }

    }
}
