using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Dao;
using Model.Code;
using ShopOnline1.Areas.Admin.Controllers;
namespace PTE01.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.infoCom = new InfoComDao().ViewDetail("Main");
            return View();

        }
        [HttpGet]
        public ActionResult Index2()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Index2b()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModels model)
        {

            var dao = new UserDao();
            var dao2 = new PersonalDao();
            var result = dao.Login(model.UserName, Encryptor.MD5Hash(model.Password), true);
            if (result == 1)
            {
                var user = dao.GetById(model.UserName);
                var userSession = new UserLogin();
                userSession.UserName = user.Username;
                userSession.DeID = user.DeID;
                userSession.Level = user.Level;
                userSession.UserID = user.CodeID;
                Session.Add(CommonConstants.USER_SESSION, userSession);
                
                TempData["Message"] = "1:Đăng nhập thành công";
                return RedirectToAction("Index", "Home");
            }
            bool result2 = false;
            //var result2 = dao2.Login(model.UserName, model.Password);
            //if (result2 == true)
            //{
            //    var user = dao2.ViewDetail(model.UserName);
            //    var userSession = new UserLogin();
            //    userSession.UserName = user.ID;
            //    userSession.DeID = user.GroupID;
            //    userSession.Level = user.Name;
            //    Session.Add(CommonConstants.USER_SESSION, userSession);
            //    return RedirectToAction("Index2", "Home");
            //}
            if (result != 1 && result2 == false)
            {
                if (result == 0)
                { TempData["Message"] = "0:Đăng nhập thất bại tsixe ton"; }
                if (result == -1)
                { TempData["Message"] = "0:Đăng nhập thất bại dekcol resu"; }
                if (result == -2)
                { TempData["Message"] = "0:Đăng nhập thất bại drowssap gnorw"; }
                if (result == -3)
                { TempData["Message"] = "0:Đăng nhập thất bại evael lanosrep"; }
            }
            return RedirectToAction("Index", "Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoginSX(LoginModels model)
        {

            var dao2 = new PersonalDao();
            var result2 = dao2.Login2(model.Password);
            if (result2 != null)
            {
                var user = dao2.ViewDetail(result2);
                var userSession = new UserLogin();
                userSession.UserName = user.ID;
                userSession.DeID = user.GroupID;
                userSession.Level = user.Name;
                Session.Add(CommonConstants.USER_SESSION, userSession);
                return RedirectToAction("Index2", "Home");
            }
            else
            { return RedirectToAction("Index2", "Login"); }


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoginSX2(LoginModels model)
        {

            var dao2 = new PersonalDao();
            var result2 = dao2.Login2(model.Password);
            if (result2 != null)
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var user = dao2.ViewDetail(result2);
                var userSession = new UserLogin();
                userSession.UserName = session.UserName;
                userSession.DeID = session.DeID;
                userSession.Level = session.Level;
                userSession.UserName2 = user.ID;
                userSession.Level2 = user.Name;
                Session.Add(CommonConstants.USER_SESSION, userSession);
                return RedirectToAction("Index2", "Home");
            }
            else
            { return RedirectToAction("Index2", "Login"); }


        }
        public ActionResult Logout()
        {
            Session[CommonConstants.USER_SESSION] = null;
            return Redirect("/");
        }
        public ActionResult LogoutSX()
        {
            Session[CommonConstants.USER_SESSION] = null;
            return Redirect("/Login/Index2");
        }
        public ActionResult ChangePassword(string pass)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool kq = new UserDao().ChangePassword(session.UserName, Encryptor.MD5Hash(pass));
            if (kq)
            {
                Session[CommonConstants.USER_SESSION] = null;
                return Redirect("/");
            }
            else
            { return Redirect("/"); }
        }
        public ActionResult ComparePassword(string pass)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var cPass = new UserDao().ViewDetail(session.UserName).Password;
            var iPass = Encryptor.MD5Hash(pass);
            bool result = cPass == iPass;
            return Json(new
            {
                status = result
            });
        }
    }
}
