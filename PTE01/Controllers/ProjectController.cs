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
using System.IO;
using System.Data;
using System.Data.OleDb;
using System.Web.UI.WebControls;
using Emgu.CV.Structure;
using iTextSharp.text.pdf.codec.wmf;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Asn1.Crmf;


namespace PTE01.Controllers
{
    public class ProjectController : BaseController
    {
        //
        public void SetViewBag()
        {
            var dao = new UserDao();
            ViewBag.listUser = dao.ListAllUser2();
        }
        public void SetViewBag2()
        {
            var dao = new PersonalDao();
            ViewBag.listUser = dao.ListAllUser();
        }
        public ActionResult Index(string searchString, int page = 1, int pageSize = 50)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            IEnumerable<ProjectList> model = null;
            model = dao.ListAllPaging1(searchString, page, pageSize, session.UserName);
            foreach (var item in model)
            {
                //item.Member = new ProjectMemberDao().ListMemberI(item.ID);
                item.ImageOwner = new UserDao().GetImage(item.CreateBy);
                item.Count1 = new TaskDao().CountCompleatProject(item.ID);
                item.Count2 = new TaskDao().CountAllProject(item.ID);
            }
            ViewBag.SearchString = searchString;
            return View(model);
        }
        public ActionResult IndexSP(string searchString, int page = 1, int pageSize = 50)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            IEnumerable<ProjectList> model = null;
            model = dao.ListAllPagingSP(searchString, page, pageSize);
            foreach (var item in model)
            {
                //item.Member = new ProjectMemberDao().ListMemberI(item.ID);
                item.ImageOwner = new UserDao().GetImage(item.CreateBy);
                item.Count1 = new TaskDao().CountCompleatProject(item.ID);
                item.Count2 = new TaskDao().CountAllProject(item.ID);
            }
            ViewBag.SearchString = searchString;
            return View(model);
        }
        public ActionResult Index2(string searchString, int page = 1, int pageSize = 50)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            IEnumerable<ProjectList> model = null;
            model = dao.ListAllPaging2(searchString, page, pageSize);
            foreach (var item in model)
            {
                //item.Member = new ProjectMemberDao().ListMemberI(item.ID);
                item.ImageOwner = new UserDao().GetImage(item.CreateBy);
                item.Count1 = new TaskDao().CountCompleatProject(item.ID);
                item.Count2 = new TaskDao().CountAllProject(item.ID);
            }
            ViewBag.SearchString = searchString;
            return View(model);
        }
        [HttpGet]
        public ActionResult Create()
        {
            SetViewBag();
            return View();
        }
        [HttpGet]
        public ActionResult Create1()
        {
            return View();
        }
        public ActionResult CreateSP()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ManageProjectSP", session.UserID);
            if (quyen)
            {
                ViewBag.IDCus = new SelectList(new CRMCustomerDao().ListAllFullName(), "ID", "Name");
                return View();
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        public ActionResult LoadDtExcel()
        {
            return View();
        }
        public FileResult DownloadTemplate()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session != null)
            {
                string filename = "template-import-task.xlsx";
                string mapfile = Server.MapPath("/App_Data/template/");
                byte[] fileBytes = System.IO.File.ReadAllBytes(mapfile + filename);
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
            }
            else { return null; }
        }
        [HttpPost]
        public ActionResult Upload(string baseData)
        {
            if (HttpContext.Request.Files.AllKeys.Any())
            {
                for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                {
                    var file = HttpContext.Request.Files["files" + i];
                    if (file != null)
                    {
                        var fileSavePath = Path.Combine(Server.MapPath("/App_Data/uploads/"), file.FileName);
                        file.SaveAs(fileSavePath);
                    }
                }
            }
            return View();
        }
        public ActionResult LoadDataFromExcelToGV(long idpro, string linkfile)
        {
            string filep = Server.MapPath(linkfile);
            //LoadDataFromExcelToGV(filep, "xlsx", "yes");
            if (linkfile != null && linkfile.Length > 3)
            {
                string con = System.Configuration.ConfigurationManager.ConnectionStrings["excelcon"].ConnectionString;
                con = String.Format(con, filep, "yes");
                System.Data.OleDb.OleDbConnection excelcon = new OleDbConnection(con);
                excelcon.Open();
                DataTable exceldta = excelcon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string excelsheetname = exceldta.Rows[0]["TABLE_NAME"].ToString();
                OleDbCommand selectcommand = new OleDbCommand("Select * from[" + excelsheetname + "]", excelcon);
                OleDbDataAdapter da = new OleDbDataAdapter(selectcommand);
                DataTable dt = new DataTable();
                da.Fill(dt);
                excelcon.Close();
                ViewBag.daTable = dt;

            }
            ViewBag.idpro = idpro;
            return View();

        }

        [HttpPost]
        public JsonResult ImportTask2(string subject)
        {


            bool result = false;
            try
            {
                int so00 = subject.IndexOf("#$00") + 5;
                int so01 = subject.IndexOf("#$01") + 5;
                int so02 = subject.IndexOf("#$02") + 5;
                int so03 = subject.IndexOf("#$03") + 5;
                int so04 = subject.IndexOf("#$04") + 5;
                int so05 = subject.IndexOf("#$05") + 4;
                long idPro = Convert.ToInt64(subject.Substring(so05).Trim());

                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var listMember = new List<string>();
                try { listMember = new ProjectMemberDao().ListID(idPro).Select(x => x.IDUse).ToList(); } catch { }
                string chuproject = new ProjectDao().ViewDetail(idPro).CreateBy;
                if (chuproject == session.UserName || listMember.Contains(session.UserName) == true)
                {
                    string chude = subject.Substring(so00, so01 - so00 - 5).Trim();
                    string desc = subject.Substring(so01, so02 - so01 - 5).Trim();
                    string owner = subject.Substring(so02, so03 - so02 - 5).Trim();
                    string date1 = subject.Substring(so03, so04 - so03 - 5).Trim();
                    string date2 = subject.Substring(so04, so04 - so03 - 5).Trim();
                    var dao = new TaskDao();
                    Task itask = new Task();
                    itask.Canceled = false;
                    itask.CreateBy = session.UserName;
                    itask.CreateDate = DateTime.Now;
                    itask.Deadline = Convert.ToDateTime(date2);
                    itask.Description = desc;
                    itask.Finish = false;
                    itask.IDPro = idPro;
                    itask.Imqualified = 3;
                    itask.Owner = owner;
                    itask.Proportion = 1;
                    itask.Rate = 0;
                    itask.Refuse = false;
                    itask.StartDate = Convert.ToDateTime(date1);
                    itask.Subject = chude;
                    itask.Type = 0;

                    var result1 = dao.Insert(itask);
                    result = true;
                    if (result1)
                    {
                        new NotificationDao().Insert(itask.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + itask.Subject, "../../Task/Edit/" + itask.ID, 1);
                    }
                }
            }
            catch { result = false; }
            return Json(new
            {
                status = result
            });

        }

        public ActionResult Edit(long id, string searchString)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var detail = new ProjectDao().ViewDetail(id);
            ViewBag.detail = detail;
            var temp = new TaskDao().ListinProject(id, searchString);
            foreach (var item in temp)
            {
                item.ImageO = new UserDao().GetImage(item.Owner);
                item.ImageC = new UserDao().GetImage(item.CreateBy);
            }
            ViewBag.listMember = new ProjectMemberDao().ListMemberI(id);
            ViewBag.listTask = temp;
            ViewBag.listKey = new ProjectDao().ListinProject(id);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.userN = session.UserName;
            ViewBag.nguoitao = session.UserName;
            ViewBag.socomment = new CommentAllDao().Count("Project", id.ToString());
            ViewBag.listPR = new DetailPTBDao().ViewListProject(id.ToString());
            ViewBag.listToDo = new TodoListDao().ListLinkType("Pro", id);
            SetViewBag();
            ViewBag.idPro = id;
            List<ProductView2> listProduct = new List<ProductView2>();
            //listProduct = new ProjectProductDao().GetBaseInfo(detail.Code);
            ViewBag.listProduct = listProduct;

            return View();
        }
        public ActionResult Edit2(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var idp = Convert.ToInt64(id);
            var nguoitao = new ProjectDao().ViewDetail(idp).CreateBy;
            if (session.UserName == nguoitao)
            {
                SetViewBag();
                var dao3 = new FullProject();
                FullProject model = dao3.GetDetail(id);
                var temp = model;
                return View(model);
            }
            else { return RedirectToAction("Index", "Project"); }
        }
        public ActionResult EditSP(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var idp = Convert.ToInt64(id);
            var pro = new ProjectDao().ViewDetail(idp);
            if (session.UserName == pro.CreateBy)
            {

                var model = new ProjectDao().ViewDetail(id);
                List<ProductView2> listProduct = new List<ProductView2>();
                listProduct = new ProjectProductDao().GetBaseInfo(pro.Code);
                ViewBag.listProduct = listProduct;
                ViewBag.listCus = new CRMCustomerDao().ListAllFullName();
                ViewBag.listUser = new UserDao().ListAllUser2();
                ViewBag.listMember = new ProjectMemberDao().ProjectMemberInfo(id);
                ViewBag.listKey = new ProjectDao().ListinProject(id);
                return View(model);
            }
            else { return RedirectToAction("IndexSP", "Project"); }
        }
        [HttpPost]
        public ActionResult CreateFastToDo(string Name, string Description, long linkid)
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
                EditDate = DateTime.Now,
                LinkID = linkid,
                LinkType = "Pro",
            };
            new TodoListDao().Insert(Task);
            return Redirect(Session["CurrentLink"].ToString());
        }
        public ActionResult Chart(long id)
        {
            //ViewBag.detail = new ProjectDao().ViewDetail(id);
            //ViewBag.listTask = new TaskDao().ListinProject(id);
            //ViewBag.listKey = new ProjectDao().ListinProject(id);
            //var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //ViewBag.userN = session.UserName;
            //ViewBag.nguoitao = session.UserName;
            //SetViewBag2();
            //ViewBag.idPro = id;
            return View();
        }
        [HttpPost]
        public ActionResult Create(FullProject cate)
        {

            var dao = new ProjectDao();
            var dao2 = new ProjectMemberDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            long id;
            cate.item.IDPar = 0;
            id = dao.Insert(cate.item, session.UserName);

            foreach (var d in cate.detail)
            {
                if (d.Name != null && d.Name != "")
                {
                    d.IDPar = id;
                    dao.Insert(d, session.UserName);
                }
            }

            foreach (var d in cate.member)
            {
                if (d.IDUse != null && d.IDUse != "" && d.IDUse != "none")
                {
                    d.IDPro = id;
                    dao2.Insert(d);
                }
            }

            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult Create1(Project cate)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            long id;
            cate.IDPar = 0;
            if (cate.StartDate == null || cate.StartDate < DateTime.Today.AddYears(-100))
            { cate.StartDate = DateTime.Today; }
            if (cate.EndDate == null || cate.EndDate < DateTime.Today.AddYears(-100))
            { cate.EndDate = DateTime.Today.AddYears(1); }
            id = dao.Insert(cate, session.UserName);
            return RedirectToAction("Edit2", "Project", new { @id = id });
        }
        [HttpPost]
        public ActionResult CreateSP(Project cate)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            long id;
            string codeprojectSP = "";
            try
            {
                string key = "PRO" + DateTime.Today.ToString("yy");
                string lastid = new ProjectDao().GetLastIDByType(key);
                codeprojectSP = new TamCode().CreateNewID(lastid, key);
            }
            catch { }
            cate.Code = codeprojectSP;
            cate.IDPar = 0;
            cate.TypeP = "SP";
            if (cate.StartDate == null || cate.StartDate < DateTime.Today.AddYears(-100))
            { cate.StartDate = DateTime.Today; }
            if (cate.EndDate == null || cate.EndDate < DateTime.Today.AddYears(-100))
            { cate.EndDate = DateTime.Today.AddYears(1); }
            cate.Published = 2;
            id = dao.Insert(cate, session.UserName);
            return RedirectToAction("EditSP", "Project", new { @id = id });
        }
        [HttpPost]
        public ActionResult Edit(Project item)
        {
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult Edit2(FullProject full)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var nguoitao = dao.ViewDetail(full.item.ID).CreateBy;
            if (session.UserName == nguoitao)
            {
                dao.Update(full.item, session.UserName);
                if (full.detail != null)
                {
                    foreach (var key in full.detail)
                    {
                        dao.Update(key, session.UserName);
                    }
                }

            }
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult EditSP(Project a)
        {
            var dao = new ProjectDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var nguoitao = dao.ViewDetail(a.ID).CreateBy;
            if (session.UserName == nguoitao)
            {
                dao.UpdateSP(a, session.UserName);
            }
            return RedirectToAction("IndexSP", "Project");
        }

        [HttpPost]
        public ActionResult AddMember(string id, string nguoimoi)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var idp = Convert.ToInt64(id);
            var nguoitao = new ProjectDao().ViewDetail(idp).CreateBy;
            if (session.UserName == nguoitao)
            {
                var work = new ProjectMember();
                var dao = new ProjectMemberDao();
                work.IDPro = Convert.ToInt64(id);
                work.IDUse = nguoimoi;
                work.Write = false;
                dao.Insert(work);
            }
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult RemoveMember(string id, string nguoimoi)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var idp = Convert.ToInt64(id);
            var nguoitao = new ProjectDao().ViewDetail(idp).CreateBy;
            if (session.UserName == nguoitao)
            {
                var dao = new ProjectMemberDao();
                var IDPro = Convert.ToInt64(id);
                var IDUse = nguoimoi;
                dao.Delete(IDPro, IDUse);
            }
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult AddKey(string id, string keyname, string keystart, string keyend)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var idp = Convert.ToInt64(id);
            var nguoitao = new ProjectDao().ViewDetail(idp).CreateBy;
            if (session.UserName == nguoitao)
            {
                var work = new Project();
                var dao = new ProjectDao();
                work.IDPar = Convert.ToInt64(id);
                work.Name = keyname;
                work.CreateDate = DateTime.Now;
                work.EndDate = Convert.ToDateTime(keyend);
                work.StartDate = Convert.ToDateTime(keystart);
                dao.Insert(work, session.UserName);
            }
            return RedirectToAction("Index", "Project");
        }
        [HttpPost]
        public ActionResult CreateTask(Task item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool quyenedit = false;
            if (item.IDPro != null)
            {
                string chuproject = new ProjectDao().ViewDetail(item.IDPro.Value).CreateBy;
                var temp = new ProjectMemberDao().CheckStatus(item.IDPro.Value, session.UserName);
                if (chuproject == session.UserName || temp == true)
                { quyenedit = true; }
            }
            if (quyenedit)
            {
                var dao = new TaskDao();
                item.CreateBy = session.UserName;
                item.CreateDate = DateTime.Now;
                item.Refuse = false;
                item.Finish = false;
                item.Canceled = false;
                if (item.IDPar == null) { item.IDPar = 0; }
                bool result = dao.Insert(item);
                if (result)
                {
                    new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1);
                }
            }
            return RedirectToAction("Edit", "Project", new { @id = item.IDPro });

        }
        [HttpGet]
        public ActionResult CreateFastTask(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListTag = new TagDao().ListByType(3, session.UserName).ToList();
            ViewBag.idPro = id;
            return View();
        }
        [HttpPost]
        public ActionResult CreateFastTask(TaskFast2 a)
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
            item.IDPro = a.IDPro;
            item.IDPar = a.IDPar;
            new TaskDao().Insert(item);

            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpPost]
        public JsonResult ChangeStatusMember(long pro, string use)
        {
            var result = new ProjectMemberDao().ChangeStatus(pro, use);
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public ActionResult ChangeTaskMember(long idpro, string user1, string user2)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            string chuproject = new ProjectDao().ViewDetail(idpro).CreateBy;

            if (chuproject == session.UserName)
            {
                var dao = new TaskDao();
                dao.ChangeUserTaskinProject(idpro, user1, user2);

            }
            return RedirectToAction("Edit", "Project", new { @id = idpro });

        }

        public ActionResult File(long id)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new ProjectFileDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            IEnumerable<ProjectFile1> model = null;
            model = dao.ListinProject(id);
            var check = new PermissionDao().CheckPermissionPRO("ViewQuotation", session.UserName);
            var check2 = new PermissionDao().CheckPermissionPRO("ViewQuotation2", session.UserName);
            foreach (var item in model)
            {
                var check3 = new ProjectDao().CheckUser4Project(session.UserName, item.IDPro);
                if (item.CreateBy != session.UserName && check == false && (item.Type == "PANA" || item.Type == "BGKD" || item.Type == "HDKD" || item.Type == "HDKD2"))
                { item.FileName = "NO"; item.Name = item.Name + "(no permission)"; }
                if (item.CreateBy != session.UserName && check2 == false && (item.Type == "BGKT" || item.Type == "BGKT2" || item.Type == "BGKT3"))
                { item.FileName = "NO"; item.Name = item.Name + "(no permission)"; }
                if (item.CreateBy != session.UserName && check3 == false && (item.Type == "YCBG" || item.Type == "YCBG2" || item.Type == "YCBG3" || item.Type == "YCBG4" || item.Type == "KHAC"))
                { item.FileName = "NO"; item.Name = item.Name + "(no permission)"; }
            }
            ViewBag.idProject = id;
            return View(model);
        }
        public ActionResult Report2(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            var temp = new TaskDao().ListinProject(id, "");
            ViewBag.detail = new TaskFullBPView1().GetDetail2(id);
            return View();
        }
        [HttpPost]
        public JsonResult AddKeyMil(string keyname, string keystart, string keyend, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    var temp = new Project() { Name = keyname, StartDate = Convert.ToDateTime(keystart), EndDate = Convert.ToDateTime(keyend), IDPar = projectID };
                    long idkey = new ProjectDao().Insert(temp, session.UserName);
                    if (idkey > 0) { kq = true; thongbao = "thành công"; } else { kq = false; thongbao = "thất bại"; }
                    return Json(new
                    {
                        Jsonketqua = kq,
                        Jsonthongbao = thongbao,
                        JsonKeyID = idkey,
                    });
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = " thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult RemoveKeyMil(long keyid, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    kq = new ProjectDao().DeleteKey(keyid, projectID);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult UpdateKeyMil(string keyname, string keystart, string keyend, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    kq = new ProjectDao().UpdateBase(projectID, keyname, keystart, keyend);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult AddMem(string username, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    var temp = new ProjectMember() { IDPro = projectID, IDUse = username, Write = false };
                    kq = new ProjectMemberDao().Insert(temp);
                    var iteminfo = new UserDao().ViewDetail(username);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                    return Json(new
                    {
                        Jsonketqua = kq,
                        Jsonthongbao = thongbao,
                        JsonUsername = iteminfo.Username,
                        JsonPerID = iteminfo.CodeID,
                        JsonPerName = iteminfo.FullName,
                    });
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = " thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult AddMems(string[] usernames, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = true;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    var dao = new ProjectMemberDao();
                    foreach (var username in usernames)
                    {
                        var temp = new ProjectMember() { IDPro = projectID, IDUse = username, Write = false };
                        if (!dao.Insert(temp)) kq = false;
                    }
                    if (kq) { thongbao = "Thêm thành công!"; } else { thongbao = "Có lỗi xảy ra khi thêm một số thành viên!"; }
                }
                catch { thongbao = "Thất bại"; kq = false; }
            }
            else { thongbao = " Thất bại, bạn không phải là người tạo dự án"; kq = false; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }

        [HttpPost]
        public JsonResult RemoveMem(string username, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    kq = new ProjectMemberDao().Delete(projectID, username);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult UpdateMemWrite(string username, long projectID, string write)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    bool temp = Convert.ToBoolean(write);
                    kq = new ProjectMemberDao().UpdateStatus(projectID, username, temp);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult RemoveProduct(string productID, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    kq = new ProjectProductDao().DeleteItem(detail.Code, productID);
                    if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        [HttpPost]
        public JsonResult AddProduct(string productID, long projectID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ProjectDao().ViewDetail(projectID);
            string thongbao = ""; bool kq = false;
            if (detail.CreateBy == session.UserName)
            {
                try
                {
                    kq = new ItemDao().CheckID(productID);
                    if (kq)
                    {
                        kq = new ProjectProductDao().Insert(detail.Code, productID);
                        if (kq)
                        {
                            var iteminfo = new ItemDao().ViewDetail(productID);
                            var groupinfo = new ItemGroupDao().ViewDetail(iteminfo.Type2);
                            thongbao = "thành công";
                            return Json(new
                            {
                                Jsonketqua = kq,
                                Jsonthongbao = thongbao,
                                JsonID = iteminfo.ID,
                                JsonName = iteminfo.Name,
                                JsonImg = iteminfo.Img,
                                JsonGroup = groupinfo.Name,
                            });
                        }
                        else { thongbao = "thất bại"; }
                    }
                    else { thongbao = "thất bại"; }
                }
                catch { thongbao = "thất bại"; }
            }
            else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
            return Json(new
            {
                Jsonketqua = kq,
                Jsonthongbao = thongbao,
            });
        }
        //[HttpPost]
        //public JsonResult AddProduct2(string productID, long projectID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var detail = new ProjectDao().ViewDetail(projectID);
        //    string thongbao = ""; bool kq = false;
        //    if (detail.CreateBy == session.UserName)
        //    {
        //        try
        //        {
        //            kq = new ItemDao().CheckID(productID);
        //            if (kq)
        //            {
        //                var iteminfo = new ItemDao().ViewDetail(productID);
        //                List<string> listolditem = detail.ListItem.Split(',').ToList();
        //                listolditem.Add(productID);
        //                string listnewitem = string.Join(",", listolditem);
        //                new ProjectDao().UpdateListItem(projectID, listnewitem);
        //                thongbao = "Thêm thành công";
        //                return Json(new
        //                {
        //                    Jsonketqua = kq,
        //                    Jsonthongbao = thongbao,
        //                    JsonID = iteminfo.ID,
        //                    JsonName = iteminfo.Name,
        //                    JsonImg = iteminfo.Img,
        //                });
        //            }
        //            else { thongbao = "Thêm thất bại"; }
        //        }
        //        catch { thongbao = "Thêm thất bại"; }
        //    }
        //    else { thongbao = "Thêm thất bại, bạn không phải là người tạo dự án"; }
        //    return Json(new
        //    {
        //        Jsonketqua = kq,
        //        Jsonthongbao = thongbao,
        //    });
        //}

        //[HttpPost]
        //public JsonResult RemoveProduct2(string productID, long projectID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var detail = new ProjectDao().ViewDetail(projectID);
        //    string thongbao = ""; bool kq = false;
        //    if (detail.CreateBy == session.UserName)
        //    {
        //        try
        //        {
        //            List<string> listolditem = detail.ListItem.Split(',').ToList();
        //            listolditem.Remove(productID);
        //            string listnewitem = string.Join(",", listolditem);
        //            kq = new ProjectDao().UpdateListItem(projectID, listnewitem);
        //            if (kq) { thongbao = "thành công"; } else { thongbao = "thất bại"; }
        //        }
        //        catch { thongbao = "thất bại"; }
        //    }
        //    else { thongbao = "thất bại, bạn không phải là người tạo dự án"; }
        //    return Json(new
        //    {
        //        Jsonketqua = kq,
        //        Jsonthongbao = thongbao,
        //    });
        //}
        //Bắt đầu từ đây
        [HttpGet]
        public ActionResult IndexProKD(string searchString, int? status, int? year, int? month, string listProject, int page=1, int pageSize=20)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ViewAllProject", session.UserName);
            
            // Nếu có quyền ViewAllProject thì xem tất cả, ngược lại chỉ lấy các dự án tự tạo hoặc là thành viên
            var model = new ProjectDao().ListAllPagingKD(searchString, status, page, pageSize, session.UserName, year, month, viewAll: check, listProject: listProject);
            
            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.Year = year;
            ViewBag.Month = month;
            ViewBag.ListProject = listProject;
            return View(model);
        }
        [HttpGet]
        public ActionResult IndexKD(long id)
        {
            var sesion = (UserLogin)Session[CommonConstants.USER_SESSION];

            // Kiểm tra quyền truy cập dự án: chỉ người tạo hoặc thành viên mới được vào
            var project = new ProjectDao().ViewDetail(id);
            if (project == null) return HttpNotFound();
            
            bool isMember = new ProjectMemberDao().IsMember(id, sesion.UserName);
            if (project.CreateBy != sesion.UserName && !isMember)
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập dự án này!!";
                return RedirectToAction("IndexProKD");
            }

            ViewBag.user = sesion.UserName;
            ViewBag.Emp = new ProjectDao().ListUserOnline();
            var temp = new TaskDao().ListinProjectKD(id);
            ViewBag.listTask = temp;
            ViewBag.listKey = new ProjectDao().ListinProject(id);
            ViewBag.id = id;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateField(long id, string field, string value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var result = new ProjectDao().UpdateField(id, field, value, session.UserName);
            if (result)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }
        [HttpPost]
        public ActionResult CreateKeyPro(ProjectKey project)
        {
            var session = (UserLogin)Session[(CommonConstants.USER_SESSION)];
            var result = new ProjectDao().CreateProjectK(project, session.UserName);
            if (result)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }
        [HttpPost]
        public ActionResult CreateParent(long id, long keyId, string key)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool hasCrud = false;
            var project = new ProjectDao().ViewDetail(id);
            if (project != null && project.CreateBy == user.UserName) hasCrud = true;
            if (!hasCrud && new ProjectMemberDao().CheckStatus(id, user.UserName)) hasCrud = true;
            
            if (!hasCrud) return Json(new { success = false, message = "Không có quyền" });

            var data = new TaskDao().CreateParent(user.UserName, id, keyId, key);
           
            return Json(new
            {
                success = true,
                data = data
            });
        }
        [HttpPost]
        public ActionResult CreateChild(long parentId, long idKey, long idPro, string key)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool hasCrud = false;
            var project = new ProjectDao().ViewDetail(idPro);
            if (project != null && project.CreateBy == user.UserName) hasCrud = true;
            if (!hasCrud && new ProjectMemberDao().CheckStatus(idPro, user.UserName)) hasCrud = true;
            
            if (!hasCrud) return Json(new { success = false, message = "Không có quyền" });

            var data = new TaskDao().CreateChild(parentId, user.UserName,idKey,idPro,key);
            return Json(new
            {
                success = true,
                data = data
            });
        }
        [HttpPost]
        public ActionResult DeleteTask(long id) 
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            var task = new TaskDao().ViewDetail(id);
            if (task != null && task.IDPro.HasValue)
            {
                bool hasCrud = false;
                var project = new ProjectDao().ViewDetail(task.IDPro.Value);
                if (project != null && project.CreateBy == user.UserName) hasCrud = true;
                if (!hasCrud && new ProjectMemberDao().CheckStatus(task.IDPro.Value, user.UserName)) hasCrud = true;
                if (!hasCrud) return Json(new { success = false, message = "Không có quyền" });
            }
            var model = new TaskDao().DeleteTask(id);
            return Json(new { success = true });
        }
        [HttpPost]
        public ActionResult DeleteKeyPro(long id)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            var keyObj = new ProjectDao().ViewDetail(id);
            if (keyObj != null && keyObj.IDPar > 0)
            {
                bool hasCrud = false;
                var project = new ProjectDao().ViewDetail(keyObj.IDPar);
                if (project != null && project.CreateBy == user.UserName) hasCrud = true;
                if (!hasCrud && new ProjectMemberDao().CheckStatus(keyObj.IDPar, user.UserName)) hasCrud = true;
                if (!hasCrud) return Json(new { success = false, message = "Không có quyền" });
            }
            var model = new ProjectDao().DeleteKeyPro(id);
            return Json(new { success = true });
        }
        [HttpGet]
        public ActionResult GetTask(long id) 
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

            bool hasCrud = false;
            if (item.IDPro.HasValue)
            {
                var project = new ProjectDao().ViewDetail(item.IDPro.Value);
                if (project != null && project.CreateBy == session.UserName) hasCrud = true;
                if (!hasCrud && new ProjectMemberDao().CheckStatus(item.IDPro.Value, session.UserName)) hasCrud = true;
            }
            ViewBag.hasCrud = hasCrud;
            ViewBag.Emp = new ProjectDao().ListUserOnline();
            var listchild = new TaskDao().ListChildTask(id);
            foreach (var temp in listchild)
            {
                temp.ImageO = new UserDao().GetImage(temp.Owner);
                temp.ImageC = new UserDao().GetImage(temp.CreateBy);
            }

            // Tính toán STT cho danh sách task phụ thuộc
            var listKey = new ProjectDao().ListinProject(item.IDPro.Value);
            var listTask = new TaskDao().ListinProjectKD(item.IDPro.Value);
            var taskIndexMap = new Dictionary<long, string>();
            int kIdx = 1;
            foreach (var k in listKey)
            {
                var ps = listTask.Where(x => x.IDKey == k.ID && x.IDPar == null).ToList();
                int pIdx = 1;
                foreach (var p in ps)
                {
                    taskIndexMap[p.ID] = kIdx + "." + pIdx;
                    var cs = listTask.Where(x => x.IDPar == p.ID).ToList();
                    int cIdx = 1;
                    foreach (var c in cs)
                    {
                        taskIndexMap[c.ID] = kIdx + "." + pIdx + "." + cIdx;
                        cIdx++;
                    }
                    pIdx++;
                }
                kIdx++;
            }

            var tasks = new ProjectDao().ListTaskPro(item.IDPro.Value, id);
            foreach (var t in tasks)
            {
                long tid = 0;
                if (long.TryParse(t.ID, out tid) && taskIndexMap.ContainsKey(tid))
                {
                    t.Name = taskIndexMap[tid] + " - " + t.Name;
                }
            }
            ViewBag.task = tasks;
            SetViewBag();

            return PartialView("_SidebarSetting", item);
        }
        [HttpPost]
        public ActionResult FinishTask(long id, Task item,HttpPostedFileBase fileBase)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ProjectDao().FinishTask(id, item, session.UserName);
            if (model)
            {
                return Json(new { success = true });

            }
            else
            {
                return Json(new { success = false });

            }

        }
        public ActionResult DependTask(long id, long? codeTask) 
        {
            var model = new ProjectDao().DependTask(id, codeTask);
            return Json(new { success = true });

        }
        [HttpPost]
        public ActionResult ImportExcel(HttpPostedFileBase file, long id)
        {
            var sesion = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (file == null)
            {
                return Json(new { success = false, message = "File rỗng" });
            }

            long rootProjectId = id; 

            new ProjectDao().ImportTasks(file, rootProjectId, sesion.UserName);

            return Json(new { success = true });
        }
        public ActionResult ImportTask(long id)
        {
            ViewBag.id = id;
            return View();
        }
        [HttpPost]
        public ActionResult CompleteTask(Task task, HttpPostedFileBase fileName2,string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ProjectDao().CompleteTask(task, fileName2, note,session.UserName);
            if (model)
            {
                return Json(new
                {
                    status = true
                });
            }
            else
            {
                return Json(new
                {
                    status = false
                });
            }
            
        }
        [HttpGet]
        public ActionResult CreateProjectKD()
        {
            ViewBag.listCus = new CRMCustomerDao().ListCombobox();
            return View();
        }
        [HttpPost]
        public ActionResult CreateProjectKD(Project item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.Published = 2; // Mặc định là Private

            var model = new ProjectDao().CreateProjectKD(item, session.UserName);
            if(model > 0)
            {
                TempData["Message"] = "1:Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại!!";

            }
            return RedirectToAction("IndexProKD");
        }

        [HttpGet]
        public ActionResult EditProjectKD(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new ProjectDao();
            var model = dao.ViewDetail(id);

            // Kiểm tra quyền: chỉ người tạo dự án hoặc thành viên dự án mới được xem
            bool isCreator = model.CreateBy == session.UserName;
            bool isMember = new ProjectMemberDao().IsMember(id, session.UserName);
            if (!isCreator && !isMember)
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập dự án này!!";
                return RedirectToAction("IndexProKD");
            }

            // Người tạo hoặc thành viên có quyền sửa (Write == true) thì mới được chỉnh sửa
            bool hasWrite = isCreator || new ProjectMemberDao().CheckStatus(id, session.UserName);
            ViewBag.isCreator = isCreator;
            ViewBag.hasWrite = hasWrite;

            ViewBag.listCus = new CRMCustomerDao().ListCombobox();
            ViewBag.listUser = new UserDao().ListAllUser2();
            ViewBag.listMember = new ProjectMemberDao().ProjectMemberInfo(id);
            
            return View(model);
        }

        [HttpPost]
        public ActionResult EditProjectKD(Project item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new ProjectDao();
            var model = dao.ViewDetail(item.ID);
            
            // Chỉ cho phép người tạo dự án thực hiện cập nhật thông tin chính
            if (model.CreateBy != session.UserName)
            {
                TempData["Message"] = "0:Chỉ người tạo dự án mới có quyền lưu thay đổi!!";
                return RedirectToAction("IndexProKD");
            }
            
            // Sử dụng phương thức Update có sẵn trong ProjectDao
            var result = dao.Update(item, session.UserName);
            
            if (result)
            {
                TempData["Message"] = "1:Cập nhật thành công!!";
            }
            else
            {
                TempData["Message"] = "0:Cập nhật thất bại!!";
            }
            return RedirectToAction("IndexProKD");
        }
        public ActionResult ReportTask()
        {
            var dao = new ProjectDao();
            ViewBag.listProjectCus = dao.ListProjectCustomersKD();
            ViewBag.listProjectCreators = dao.ListProjectCreatorsKD();

            // Lấy dữ liệu cho Báo cáo Tiến độ dự án
            var listTask = dao.ListTaskProKD();
            var listProject = dao.ListProKD();
            var model = dao.ReportKD2(listProject, listTask);

            return View(model);
        }
        public ActionResult ReportKD2()
        {
            var project = new ProjectDao();
            var listTask = project.ListTaskProKD();
            var listProject = project.ListProKD();
            var model = new ProjectDao().ReportKD2(listProject, listTask);
          
            return View(model);
        }
        public ActionResult IndexWBS()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ViewAllProject", session.UserName);
            if (check)
            {
                var model = new CRMProjectWBSDao().ListAllCustomerWBS();
                ViewBag.username = session.UserName;
                SetViewBag();
                return View("IndexWBSCus", model);
            }
            else
            {
                TempData["Message"] = "0:Không có quyền xem!!";
                return RedirectToAction("ReportTask");
            }
            
            
        }

        public ActionResult CreateWBS()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListProject = new ProjectDao().ListProjectWBS(session.UserName);
            return View();
        }

        [HttpPost]
        public ActionResult CreateWBS(CRMProjectWBS model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            model.CreateBy = session.UserName;
            model.CreateDate = DateTime.Now;
            
            new CRMProjectWBSDao().Insert(model);
            return RedirectToAction("IndexWBSPro");
        }

        public ActionResult EditWBS(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.ListProject = new ProjectDao().ListProjectWBS(session.UserName);
            var model = new CRMProjectWBSDao().ViewDetail(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult EditWBS(CRMProjectWBS model)
        {
            new CRMProjectWBSDao().Update(model);
            return RedirectToAction("IndexWBSPro");
        }

        public ActionResult DeleteWBS(long id)
        {
            var result = new CRMProjectWBSDao().Delete(id);
            return Json(new { success = result });
        }

        [HttpPost]
        public ActionResult ShareWBS(long id, string[] users)
        {
            try
            {
                string sharedTo = "";
                if (users != null && users.Length > 0)
                {
                    sharedTo = "," + string.Join(",", users) + ",";
                }
                var result = new CRMProjectWBSDao().UpdateShare(id, sharedTo);
                return Json(new { success = result });
            }
            catch (Exception)
            {
                return Json(new { success = false });
            }
        }

        public ActionResult ViewWBS(long id)
        {
            var wbs = new CRMProjectWBSDao().ViewDetail(id);
            var projectIds = wbs.ListProject
                .Split(',')
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(long.Parse)
                .ToList();
            var project = new ProjectDao();
            var listTask = project.ListTaskProKD();
            var listProject = project.ListProKD().Where(p => projectIds.Contains(p.ID)).ToList();
            ViewBag.ProjectReportVM = new ProjectDao().ReportKD2(listProject, listTask);
            if (wbs == null) return HttpNotFound();

            var ids = new List<long>();
            if (!string.IsNullOrEmpty(wbs.ListProject))
            {
                foreach (var part in wbs.ListProject.Split(','))
                {
                    long pid;
                    if (long.TryParse(part.Trim(), out pid))
                        ids.Add(pid);
                }
            }

            ViewBag.Projects = new CRMProjectWBSDao().GetProjectsByIds(ids);
            return View(wbs);
        }

        public ActionResult IndexWBSPro()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new CRMProjectWBSDao().ListAll(session.UserName);
            ViewBag.username = session.UserName;
            SetViewBag();
            return View("IndexWBS", model);
        }

        public ActionResult ViewWBSCustomer(string customer)
        {
            if (string.IsNullOrEmpty(customer)) return HttpNotFound();

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var wbs = new CRMProjectWBSDao().GetWBSCustomerDetail(customer);
            if (wbs == null) return HttpNotFound();

            var projectIds = wbs.ListProject
                .Split(',')
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(long.Parse)
                .ToList();

            var project = new ProjectDao();
            var listTask = project.ListTaskProKD();
            var listProject = project.ListProKD().Where(p => projectIds.Contains(p.ID)).ToList();

            ViewBag.ProjectReportVM = new ProjectDao().ReportKD2(listProject, listTask);
            ViewBag.Projects = new CRMProjectWBSDao().GetProjectsByIds(projectIds);
            ViewBag.username = session.UserName;

            return View(wbs);
        }

        public ActionResult GetDashboard(int? year, int? month, string customer, string creator)
        {
           
            var data = new ProjectDao().GetDashboard(year, month, customer, creator);

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}
