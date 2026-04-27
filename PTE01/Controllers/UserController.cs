using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.EF;
using Model.Dao;
using PagedList;
using Model.Code;
using ShopOnline1.Areas.Admin.Controllers;

namespace PTE01.Controllers
{
    public class UserController : BaseController
    {
        //
        // GET: /User/
      
        public void SetViewBag(long selectedId)
        {
            var dao = new DepartmentDao();
            ViewBag.DeID = new SelectList(dao.ListAll(), "ID", "Name", selectedId);
        }
        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);
            IEnumerable<User> model = null;
            if (check1)
            {
                var dao = new UserDao();
                 model = dao.ListAllPaging1(searchString, page, pageSize); 
                ViewBag.SearchString = searchString;
                ViewBag.permission = check1;
                return View(model);
            }
            else
            { TempData["Message"] = "0:Bạn không có quyền truy cập tính năng này";
               return RedirectToAction("Index", "Home"); }
            
        }
        [HttpGet]
        public ActionResult Create()
        {
            Session["FOLDERPATH_SESSION"] = "NhanVien";
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);
            ViewBag.permission = check1;
            SetViewBag(0);
            return View();
        }
        [HttpGet]
        public ActionResult Create1()
        {
            Session["FOLDERPATH_SESSION"] = "User";
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermission("ManageUser", session.UserName);
            if (check1)
            {
                ViewBag.permission = check1;
                ViewBag.DeID = new SelectList(new DepartmentDao().ListAll(), "ID", "Name", null);
                ViewBag.CodeID = new SelectList(new PersonalDao().DropdrowlistAllPersonal(), "ID", "Name", null);
                ViewBag.BossPer = new SelectList(new UserDao().DropdrowlistAllUser(), "ID", "Name", null);

                return View();
            }
            else
            { TempData["Message"] = "0:Bạn không có quyền truy cập tính năng này";
                return RedirectToAction("Index", "Home"); }
        }


        public ActionResult Edit(string userName)
        {
            Session["FOLDERPATH_SESSION"] = "NhanVien";
            var user = new UserDao().ViewDetail(userName);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);          
            
            if (check1)
            {
                ViewBag.DeID = new SelectList(new DepartmentDao().ListAll(), "ID", "Name", user.DeID);
                ViewBag.CodeID = new SelectList(new PersonalDao().DropdrowlistAllPersonal(), "ID", "Name", user.CodeID);
                ViewBag.BossPer = new SelectList(new UserDao().DropdrowlistAllUser(), "ID", "Name", user.BossPer);
                return View(user);
            }
            else
            { return RedirectToAction("Index", "Home"); }
        }
        public ActionResult Edit1(string userName)
        {
            Session["FOLDERPATH_SESSION"] = "NhanVien";
            var user = new UserDao().ViewDetail(userName);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);
            if (check1)
            {
                ViewBag.permission = check1;
                ViewBag.DeID = new SelectList(new DepartmentDao().ListAll(), "ID", "Name", user.DeID);
                ViewBag.CodeID = new SelectList(new PersonalDao().DropdrowlistAllPersonal(), "ID", "Name", user.CodeID);
                ViewBag.BossPer = new SelectList(new UserDao().DropdrowlistAllUser(), "ID", "Name", user.BossPer);

                return View();
            }
            else
            { return RedirectToAction("Index", "Home"); }
     
        }

        [HttpPost]
        public ActionResult Create(User user)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);
            if (check1)
            {
                string fullname = new PersonalDao().GetFullName(user.CodeID);
                var dao = new UserDao();
                var encryptedMd5Pas = Encryptor.MD5Hash(user.Password);

                user.FullName = fullname;
                user.Password = encryptedMd5Pas;
                var kq = dao.Insert(user);
                if(kq !="error")
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else { TempData["Message"] = "0:Thao tác thất bại do User này đã được tạo"; }
            }
            else { TempData["Message"] = "0:Bạn không có quyền truy cập tính năng này"; }
            return RedirectToAction("Index", "User");
        }
        [HttpPost]
        public ActionResult Edit(User user)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check1 = new PermissionDao().CheckPermissionPRO("ManageUser", session.UserName);
            if (check1)
            {
                var dao = new UserDao();
                if (!string.IsNullOrEmpty(user.Password))
                {
                    var encryptedMd5Pas = Encryptor.MD5Hash(user.Password);
                    user.Password = encryptedMd5Pas;
                }
                string fullname = new PersonalDao().GetFullName(user.CodeID);
                user.FullName = fullname;
                var kq = dao.Update(user);
                if (kq ==true)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else { TempData["Message"] = "0:Thao tác thất bại"; }
            }
            else { TempData["Message"] = "0:Bạn không có quyền truy cập tính năng này"; }
            return RedirectToAction("Index", "User");
        }
        [HttpDelete]
        public ActionResult Delete(string userName)
        {
            new UserDao().Delete(userName);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public JsonResult ChangeStatus(string userName)
        {
            var result = new UserDao().ChangeStatus(userName);
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public JsonResult ChangeOffMail(string user)
        {
            var result = new UserDao().ChangeOffMail(user);
            return Json(new
            {
                status = result
            });
        }

    }
}
