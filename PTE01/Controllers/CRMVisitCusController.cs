using Model.Code;
using Model.Dao;
using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace PTE01.Controllers
{
    public class CRMVisitCusController : Controller
    {
        //
        // GET: /CRMVisitCus/
        public CRMVisitCusController()
        {
            //var cus = new CRMCustomerDao().ListAllName();
            //ViewBag.Cus = cus.Select(x => new SelectListItem
            //{
            //    Value = x.ID.ToString(),
            //    Text = x.Name
            //});
            var emp = new UserDao().ListAllUser2();
            ViewBag.Emp = emp;
        }
        public ActionResult Index(string search, int page = 1, int pageSize = 10)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            //quyền vào 
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var permission = new PermissionDao().CheckPermissionPRO("CRMVisitCusManage", session.UserName);
            if (permission)
            {
                var model = new CRMVisitCusDao().GetAll(search, page, pageSize);
                //hình ảnh
                foreach (var item in model)
                {
                    item.PICImage = new PersonalDao().ViewDetail(item.PICID).Image;
                }
                ViewBag.SearchString = search; ViewBag.Page = page; ViewBag.PageSize = pageSize;
                return View(model);
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Index","Home");
            }

        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //quyền View
            var permission = new PermissionDao().CheckPermissionPRO("CRMVisitCusManage", session.UserName);
            if (permission)
            {
                var model = new CRMVisitCus();
                model.PIC = session.UserName;
                ViewBag.PerTG1 = new SelectList(ViewBag.Emp, "UserName", "FullName", model.PIC);
                //list khách hành
                ViewBag.Cus = new SelectList(new CRMCustomerDao().ListAllFullName(), "ID", "Name");
                return View();
            }
            else
            {
                TempData["Message"] = "0:Không có quyền";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult Create(CRMVisitCus1 model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //quyền tạo
            var permission = new PermissionDao().CheckPermissionPRO("CRMVisitCusManage", session.UserName);
            if (permission)
            {
                var result = new CRMVisitCusDao().Create(model, session.UserID);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Detail(long id)
        {
            var model = new CRMVisitCusDao().Find(id);
            var infoCus = new CRMVisitCusDao().GetInfoCus();
            ViewBag.InfoCus = infoCus;
            ViewBag.Cus = new SelectList(new CRMCustomerDao().ListAllFullName(), "ID", "Name");
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(long id, CRMVisitCus1 viewModel)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new CRMVisitCusDao().Find(id);
            //chỉnh sửa
            if (session.UserID == model.CreateBy || session.UserName == model.PIC)
            {
                new CRMVisitCusDao().Edit(id, viewModel);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public JsonResult FindFullNameCus(long id)
        {
            List<Model.View.Dropdownlist1> model = new CRMVisitCusDao().ListAllName(id).ToList();
            return Json(new { status = model }, JsonRequestBehavior.AllowGet);
        }
    }
}
