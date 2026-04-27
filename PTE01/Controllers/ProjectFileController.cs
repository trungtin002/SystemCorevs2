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
    public class ProjectFileController : BaseController
    {
        //
        // GET: /ProjectFile/

        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new ProjectFileDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            IEnumerable<ProjectFile1> model = null;
            model = dao.ViewListPage(searchString, page, pageSize);
       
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

            ViewBag.SearchString = searchString;

            return View(model);
        }
       
        public ActionResult View(long id)
        {
            //var dao3 = new FullProjectFile();
            //FullProjectFile item = dao3.GetDetail(id);
            //ViewBag.detail = item;
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "ProjectFile/" + session.UserName;

            ViewBag.cProject1 = new ProjectDao().ListforUser1(session.UserName);
            ViewBag.cProject2 = new ProjectDao().ListforUser2(session.UserName);
            return View();
        }
        [HttpGet]
        public ActionResult CreatePro(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "ProjectFile/" + session.UserName;
            ViewBag.idProject = id;
            ViewBag.cProject1 = new ProjectDao().ListforUser1(session.UserName);
            ViewBag.cProject2 = new ProjectDao().ListforUser2(session.UserName);
            return View();
        }

        [HttpPost]
        public ActionResult Create(ProjectFile a)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new ProjectFileDao();
            a.CreateBy = session.UserName;
            a.CreateDate = DateTime.Now;
            dao.Insert(a);
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var temp = new ProjectFileDao().ViewDetail(id);
            if (temp.CreateBy==session.UserName)
            {
                ViewBag.cProject1 = new ProjectDao().ListforUser1(session.UserName);
                ViewBag.cProject2 = new ProjectDao().ListforUser2(session.UserName);
                Session["FOLDERPATH_SESSION"] = "ProjectFile/" + session.UserName;
                
                return View(temp);
            }
            else
            { return Redirect(Session["CurrentLink"].ToString()); }
        }
        [HttpPost]
        public ActionResult Edit(ProjectFile work)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var nguoitao = new ProjectFileDao().ViewDetail(work.ID).CreateBy;
            if (nguoitao == session.UserName)
            {
                new ProjectFileDao().Update(work);
            }           
            return Redirect(Session["CurrentLink"].ToString());
        }
       



    }
}
