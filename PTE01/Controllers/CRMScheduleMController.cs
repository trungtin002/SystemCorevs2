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
using System.Web.Script.Serialization;
using System.IO;

namespace PTE01.Controllers
{
    public class CRMScheduleMController : BaseController
    {
        //
        // GET: /CRMScheduleM/

        public void SetViewBag(long id1)
        {
            var dao1 = new CRMContactDao();
            ViewBag.IDCon = new SelectList(dao1.ListDropdownlist(), "ID", "Name", id1);
            var dao = new UserDao();
            ViewBag.listUser = dao.ListAllUser2();
        }
        public void SetViewBag()
        {
            var dao1 = new CRMContactDao();
            ViewBag.IDCon = new SelectList(dao1.ListDropdownlist(), "ID", "Name");
            var dao = new UserDao();
            ViewBag.listUser = dao.ListAllUser2();
        }
        public ActionResult Index(string searchString, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new CRMScheduleMDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            IEnumerable<ScheduleM01> model = null;
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {
                model = dao.ListAllPaging(searchString, page, pageSize);
                ViewBag.SearchString = searchString;
                return View(model);
            }
            else
            { return RedirectToAction("Index", "Home"); }
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {

                SetViewBag();
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public ActionResult Create(CRMScheduleM item, HttpPostedFileBase LinkFile)
        {

                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
                var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
                var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
                if (check || maBP == 11)
                {
                    var dao = new CRMScheduleMDao();
                    var result= dao.Insert(item, session.UserName, LinkFile);
                }
                return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {
                var model = new CRMScheduleMDao().ViewDetail(id);
                SetViewBag(model.IDCon);
                return View(model);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpPost]
        public ActionResult Edit(CRMScheduleM item, HttpPostedFileBase LinkFile)
        {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var model = new CRMScheduleMDao().ViewDetail(item.ID);
                if (model.CreateBy ==session.UserName)
                {
                    var dao = new CRMScheduleMDao();
                    var result = dao.Update(item, LinkFile); 
                }
                return Redirect(Session["CurrentLink"].ToString());
        }
       
    }
}
