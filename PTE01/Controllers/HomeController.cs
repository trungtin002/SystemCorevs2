using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.EF;
using Model.Code;
using Model.Dao;



namespace PTE01.Controllers
{
    public class HomeController : BaseController
    {
        [HttpPost]
        public int AutoRefesh()
        {
            return (Session["USER_SESSION"] != null) ? 1 : 0;
        }
        public ActionResult Notification()
        {
            return PartialView();
        }
        public ActionResult AlertSession()
        {
            return PartialView();
        }
        public ActionResult Chat()
        {           
            return View();
        }
        public ActionResult Index()
        {
            //new APIERP().CallStoredProcedureUpdateInfoPRtoPO("PO00001240",1, "515093",1);
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var daom = new MenuIconDao();
            //var dao = new PersonalDao();          
            //var manv = session.UserID;
            //ViewBag.perProfile = dao.GetProfile(dao.ViewDetail(manv));
            //ViewBag.perBirthday = new PersonalDao().BirthDay(DateTime.Now.Month);
            //ViewBag.perOffline = new ProposalLeaveDao().GetInMonth();
            //ViewBag.listPermission = new PermissionDao().GetList(session.UserName);
            //ViewBag.userProfile = new UserDao().ViewDetail(session.UserName);
            bool customizemenu= new MenuIconDao().CheckType(session.UserName);
            List<MenuIcon> lmenuicon = new List<MenuIcon>();
            if(customizemenu)
            { lmenuicon = new MenuIconDao().ListType(session.UserName);  }
            else
            { lmenuicon = new MenuIconDao().ListType("Home"); }
            ViewBag.lmenuiconnew = daom.ListType("New");
            ViewBag.lmenuicon = lmenuicon;
            new DocumentCoreOfficialDao().GetSimilar();


            return View();
        }
        public ActionResult Index2()
        {
            return View();
        }
        public ActionResult WMS()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("WMS");
            return View();
        }
        public ActionResult HRM()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("HRM");
            return View();
        }
        public ActionResult CRM()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("CRM");
            return View();
        }
        public ActionResult CMMS()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("CMMS");
            return View();
        }
        public ActionResult PM()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("PM");
            return View();
        }
        public ActionResult DDS()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("DDS");
            return View();
        }
        public ActionResult DDSNip()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("DDS");
            return View();
        }
        public ActionResult PSP()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("PSP");
            return View();
        }
        public ActionResult MES()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("MES");
            return View();
        }
        public ActionResult OTT()
        {
            ViewBag.lmenuiconnew = new MenuIconDao().ListDefault("OTT");
            return View();
        }
        public ActionResult QC01()
        {
            
            return View();
        }
        public ActionResult QMS01()
        {

            return View();
        }
        public ActionResult ERP00()
        {

            return View();
        }
        public ActionResult ERP01()
        {

            return View();
        }
        public ActionResult ERP02()
        {

            return View();
        }
        public ActionResult ERP03()
        {

            return View();
        }
        public ActionResult ERP04()
        {

            return View();
        }
        public ActionResult ERP05()
        {

            return View();
        }
        public ActionResult ERP06()
        {

            return View();
        }
        //public ActionResult Index3()
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var dao=new PersonalDao();
        //    var manv = new UserDao().ViewDetail(session.UserName).CodeID;
        //    ViewBag.perProfile = dao.GetProfile(dao.ViewDetail(manv));
        //    ViewBag.perBirthday = new PersonalDao().BirthDay(DateTime.Now.Month);
        //    ViewBag.perOffline = new ProposalLeaveDao().GetInMonth();
        //    return View();
        //}
        public ActionResult Header()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var owner = new UserDao();
            
            ViewBag.infouser = owner.ViewInfo1(session.UserName);
            return View();
        }
        public ActionResult Header3()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new NotificationDao();
            ViewBag.avatar = new UserDao().GetImage(session.UserName);
            //ViewBag.not0a = dao.Count(session.UserName, 0);
            ViewBag.not01 = dao.Count(session.UserName, 1);
            //ViewBag.not02 = dao.Count(session.UserName, 2);
            ViewBag.not03 = dao.Count(session.UserName, 3);
            ViewBag.not04 = dao.Count(session.UserName, 4);
            ViewBag.not05 = dao.Count(session.UserName, 5);
            ViewBag.not06 = dao.Count(session.UserName, 6);
            var dao2 = new ProposalToBuyDao();
            int nota02 = 0;
            bool check1 = new PermissionDao().CheckPermission("ApprovalBuy", session.UserName);
            var groupid = new PersonalDao().ViewDetail(session.UserID).GroupID;
            var groupid2 = new PersonalDao().ViewDetail(session.UserID).GroupID2;
            if (check1)
            { nota02 = dao2.CountListPageGD(session.UserID); }    
            else
            {
                if(groupid==12)
                { nota02 = dao2.CountListPageBGD(session.UserID); }    
                else
                { if (groupid2 == "3")
                    { nota02 = dao2.CountListPageTBP(session.UserID); }    
                else
                    { nota02 = dao2.CountListPageNV(session.UserName); }    
                }    
            }

            ViewBag.not02 = nota02;
            return View();
        }
        public ActionResult LeftMenu3()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new UserDao().ViewDetail(session.UserName);
            ViewBag.infoCom = new InfoComDao().ViewDetail("Main");
            ViewBag.infoUser = model;
            ViewBag.avatar = new UserDao().GetImage(session.UserName);
            return PartialView(model);
        }
        public ActionResult LeftMenu2()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new PersonalDao().ViewDetail(session.UserName);
            ViewBag.infoUser = model.Name;
            ViewBag.avatar = model.Image;
            if (session.UserName2 != null)
            {
                var model2 = new PersonalDao().ViewDetail(session.UserName2);
                ViewBag.infoUser2 = model2.Name;
                ViewBag.avatar2 = model2.Image;
            }
            return PartialView(model);
        }
        //public JsonResult ReqSes()
        //{
        //    return Json(new
        //    {
        //        status = true
        //    });
        //}
    }
}
