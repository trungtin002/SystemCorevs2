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
    public class DocumentController : BaseController
    {
        //
        // GET: /Document/
        public void SetViewBag(long cchecked1,long? cchecked2=1,long? cchecked3=1)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao1 = new CategoryDocumentDao();
            var dao2 = new DocumentDao();
            var dao3 = new ExamDao();
           
            ViewBag.CateID = new SelectList(dao1.ListAll(session.UserName), "ID", "Name", cchecked1);
            ViewBag.DocID = new SelectList(dao2.ListNameAll(), "ID", "Name", cchecked2);
            ViewBag.TestID = new SelectList(dao3.ListNameAll(), "ID", "Name", cchecked3);
            //ViewBag.DocID = dao2.ListNameAll();

        }

        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();
            var dao2 = new DocumentPersonalDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            ViewBag.userName = session.UserName;
            IEnumerable<DocumentView1> model = null;
            model = dao.ViewListPage(searchString, page, pageSize);
            if(model != null)
            {
                foreach(var item in model)
                {
                    item.Readed = dao2.GetReaded(item.ID, maNV);
                    item.DateReaded = dao2.GetTime(item.ID, maNV);
                }
            }
            ViewBag.SearchString = searchString;
            ViewBag.TopTeen = dao.ListFeature(50);
            ViewBag.CateDoc = new CategoryDocumentDao().ListAll();
            ViewBag.CateOwner = new CategoryDocumentDao().ListAll(session.UserName);
            return View(model);
        }

        public ActionResult Training(string searchString, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();
            var dao2 = new DocumentPersonalDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            ViewBag.userName = session.UserName;

            // Gọi phương thức từ DAO mới lấy danh sách tài liệu đào tạo (CateID = 9)
            var model = dao.ViewListTrainingPage(searchString, page, pageSize);

            if (model != null)
            {
                foreach (var item in model)
                {
                    item.Readed = dao2.GetReaded(item.ID, maNV);
                    item.DateReaded = dao2.GetTime(item.ID, maNV);
                }
            }
            ViewBag.SearchString = searchString;
            ViewBag.CateOwner = new CategoryDocumentDao().ListAll(session.UserName);
            return View(model);
        }
        public ActionResult Index3(string searchString, int page = 1, int pageSize = 40)
        {
            return View();
        }
        public ActionResult Index2(string searchString, int page = 1, int pageSize = 400)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();            
            IEnumerable<DocumentView1> model = null;
            model = dao.ViewListPage(searchString, page, pageSize);
            ViewBag.SearchString = searchString;
            return View(model);
        }
        public ActionResult View(long id)
        {
            //var dao3 = new FullDocument();
            //FullDocument item = dao3.GetDetail(id);
            //ViewBag.detail = item;
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            
                Session["FOLDERPATH_SESSION"] = "TaiLieu/"+session.UserName;
                SetViewBag(1, 1, 1);
                return View();
            
        }

        [HttpPost]
        public ActionResult Create(Document a)
        {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var dao = new DocumentDao();
                a.CreateBy = session.UserName;
                a.CreateDate = DateTime.Now;
                dao.Insert(a);
                return Redirect(Session["CurrentLink"].ToString());
        }

        [HttpGet]
        public ActionResult CreateTraining()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "TaiLieu/" + session.UserName;
            SetViewBag(9, 1, 1); // Thiết lập ViewBag với CateID mặc định là 9 (Đào tạo nội bộ)
            
            var model = new Document
            {
                CateID = 9,
                CreateBy = session.UserName,
                CreateDate = DateTime.Now
            };
            return View(model);
        }

        [HttpPost]
        public ActionResult CreateTraining(Document a, HttpPostedFileBase fileUpload)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new DocumentDao();
            a.CreateBy = session.UserName;
            a.CreateDate = DateTime.Now;
            a.CateID = 9; // Luôn mặc định là đào tạo nội bộ (CateId = 9)
            dao.Insert(a, fileUpload);
            return Redirect("/Document/Training");
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var temp = new DocumentDao().ViewDetail(id);
            var dao2 = new DocumentPositionDao();
            
            Session["FOLDERPATH_SESSION"] = "TaiLieu/" + session.UserName;
            SetViewBag(temp.CateID,temp.DocID,temp.TestID);
            IEnumerable<DocumentPosition1> pos = null;
            pos = new DocumentPositionDao().ListNameAll(id);
            if (pos != null)
            {
                foreach (var item in pos)
                {
                    item.Status1 = dao2.GetStatus1(item.DocID,item.PosID);
                }
            }
            ViewBag.cStatus = new DocumentPositionDao().CheckAllStatus(id);
            ViewBag.listPos = pos;
            return View(temp);
          
        }
        [HttpPost]
        public ActionResult Edit(Document work)
        {

                var session = (UserLogin)Session[CommonConstants.USER_SESSION];

                    new DocumentDao().Update(work);

                return Redirect(Session["CurrentLink"].ToString());

        }
        public JsonResult ChangeStatusRead(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var detail = new DocumentPersonalDao();
            bool result = detail.ChangeStatus(id, maNV);
            return Json(new
            {
                status = result
            });

        }
        public JsonResult ChangeStatusDocumentPos(long docid,long posid)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var detail = new DocumentPositionDao();
            bool result = detail.ChangeStatus(docid, posid);
            return Json(new
            {
                status = result
            });

        }
        public ActionResult ChangeStatusDocumentAllPos(long docid, string stat)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var detail = new DocumentPositionDao();
            bool st = Convert.ToBoolean(stat);
             detail.ChangeAllStatus(docid,st);
             return RedirectToAction("Edit", "Document", new { @id = docid});

        }
        public ActionResult SearchAdvance1(string docid, string perid, string depid, string ngay1, string ngay2)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var checkeditcost = new PermissionDao().CheckPermissionPRO("ViewReportDocument", session.UserName);
            IEnumerable<DocumentReaded1> model = null;
            if ((docid == null || docid == "null") && (perid == null || perid == "null") && (depid == null || depid == "null") &&  (ngay1 == null || ngay1 == "") && (ngay2 == null || ngay2 == ""))
            { model = null; }
            else
            {
                model = dao.SearchAdvance1(docid, perid, depid, ngay1, ngay2);
            }
            ViewBag.cCenter = new PersonalGroupDao().ListName();
            ViewBag.cUser = new UserDao().ListAllUser4();
            ViewBag.cDocument = new DocumentDao().ListAll();
            
           
            return View(model);
        }
        public ActionResult SearchAdvance2(string docid, string perid, string depid)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var checkeditcost = new PermissionDao().CheckPermissionPRO("ViewReportDocument", session.UserName);
            IEnumerable<DocumentReaded2> model = null;
            if ((docid == null || docid == "null") && (perid == null || perid == "null") && (depid == null || depid == "null") )
            { model = null; }
            else
            {
                var  dao2= new DocumentPersonalDao();
                model = dao.SearchAdvance2(docid, perid, depid);
                foreach(var item in model)
                {
                    item.DateRead = dao2.GetTime(item.DocID, item.PerID);
                }
            }
            ViewBag.cCenter = new PersonalGroupDao().ListName();
            ViewBag.cUser = new UserDao().ListAllUser4();
            ViewBag.cDocument = new DocumentDao().ListAll();
            return View(model);
        }
        public ActionResult SearchAdvance3()
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new DocumentDao();
            var dao2 = new DocumentPersonalDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var chucvu = new PersonalDao().ViewDetail(maNV).IDPosition;
            IEnumerable<DocumentView1> model = null;
            model = dao.SearchAdvance3(chucvu);
            if (model != null)
            {
                foreach (var item in model)
                {
                    item.Readed = dao2.GetReaded(item.ID, maNV);
                    item.DateReaded = dao2.GetTime(item.ID, maNV);
                }
            }

            ViewBag.TopTeen = dao.ListFeature(50);
            ViewBag.CateDoc = new CategoryDocumentDao().ListAll();
            ViewBag.CateOwner = new CategoryDocumentDao().ListAll(session.UserName);
            return View(model);
        }



    }
}
