using Model.Code;
using Model.Dao;
using Model.EF;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers.TAM
{
    public class BOSActionController : BaseController
    {
        public ActionResult Infor(long ID)
        {
            var model = new BOSActionDao().ListByIDBOS(ID).ToList();
            return View(model);
        }
        public ActionResult GrantByID(long ID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var BOS = new BOSDao().ViewDetail(ID);
            bool quyenADMIN = new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName);
            if (quyenADMIN || BOS.PerID == session.UserID)
            {
               
                ViewBag.Dept = new BOSDeptDao().ListAllGanted().ToList();
                ViewBag.ListContent = new BOSContentDao().ListAll("").Select(x => x.Type).Distinct().ToList();
                ViewBag.BOS = BOS;
                ViewBag.quyenADMIN = quyenADMIN;
                return View();
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }
        }
        public ActionResult Accomplished(long IDBOS)
        {
            new BOSDao().Accomplished(IDBOS);
            //new TaskDao().UpdateStatus(new BOSDao().UpdateGrant(IDBOS));
            return RedirectToAction("Index", "BOS");
        }
        public ActionResult Grant(string ContentID, int deptID, string facID, long BOSID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var BOS = new BOSDao().ViewDetail(BOSID);
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName) || BOS.PerID == session.UserID)
            {
                ViewBag.bos = ContentID;
                ViewBag.BOSID = BOSID;
                ViewBag.deptID = deptID;
                ViewBag.deptName = new BOSDeptDao().ViewDetail(deptID).Name;
                ViewBag.facID = facID;
                ViewBag.ListContent = new BOSContentDao().ListGrant(ContentID, deptID, facID);
                return View();
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }
        }
        [HttpPost]
        public string Upload(string baseData)
        {
            var Name = "";
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var IDBOS = long.Parse(HttpContext.Request.Form["IDBOS"]);
            var FacID = HttpContext.Request.Form["FacID"];
            var DeptID = int.Parse(HttpContext.Request.Form["DeptID"]);
            var Start = int.Parse(HttpContext.Request.Form["Start"]);
            var End = int.Parse(HttpContext.Request.Form["End"]);
            for (int i = Start; i <= End; i++)
            {
                var item = new BOSAction { BOSID = IDBOS, FacID = FacID, DeptID = DeptID, Date = DateTime.Now, CreateBy = session.UserName, PerID = session.UserID };
                try
                {
                    item.ContentID = long.Parse(HttpContext.Request.Form["ContentID" + i]);
                    item.PointOK = int.Parse(HttpContext.Request.Form["OK" + i]);
                    item.PointNG = int.Parse(HttpContext.Request.Form["NG" + i]);
                    item.Note = HttpContext.Request.Form["Note" + i];
                    item.Mobile = Request.Browser.IsMobileDevice;
                    new BOSActionDao().Insert(item);
                }
                catch { }
            }
            new BOSDao().UpdateGrant(IDBOS);
            //new TaskDao().UpdateStatus(new BOSDao().UpdateGrant(IDBOS));
            return Name;
        }
    }
}
