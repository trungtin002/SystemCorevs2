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
    public class FixRequestController : BaseController
    {


        public ActionResult Index(string searchString, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new FixRequestDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.userName = session.UserName;
         
            IEnumerable<FixRequest1> model = null;
            var checkviewall = new PermissionDao().CheckPermissionPRO("ViewAllFixRequest", session.UserName);
            if (checkviewall)
            { model = dao.ViewListPage11(searchString, page, pageSize); }
            else
            { model = dao.ViewListPage12(searchString,session.UserID, page, pageSize); }

            ViewBag.SearchString = searchString;
            return View(model);
        }
         [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "Fix/" + session.UserName;
            //SetViewBag("loi.nguyen", "loi.nguyen");
            var listleader = new PermissionDao().GetListPermissionPRO("FixRequestLeader");
            ViewBag.listleader = listleader;
            return View();
        }

        public ActionResult Create(FixRequest a)
        {
                var dao = new FixRequestDao();
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                Session["FOLDERPATH_SESSION"] = "Fix/" + session.UserName;
                a.CreateBy = session.UserName;
                a.CreateDate = DateTime.Now;
                long id = dao.Insert(a);
                string uTBP = new UserDao().GetmyTBP(session.UserName);
                // Insert Notification
                new NotificationDao().Insert(uTBP, "Duyệt Yêu Cầu Sửa Chữa", "Bạn có 1 yêu cầu sửa chữa cần duyệt với chủ đề: " + a.DeviceName , "../../FixRequest/Edit/" + a.ID, 4);
                // End Insert Notification
                return Redirect(Session["CurrentLink"].ToString());

            //var userH = new UserDao().GetInfoSendMailUser(uTBP);
            //    //var userX = new UserDao().GetInfoSendMailHODUser(a.CreateBy);
            //    var userY = new UserDao().GetInfoSendMailUser(a.CreateBy);
            //    var mail = new SendEmail();
            //    mail.Send("system@pte.vn", userH.Email, "[SYSTEM PTE] YEU CAU SUA CHUA THIET BI", "Gửi anh/chị " + userH.FullName + " . Nhân Viên: " + userY.FullName + " thuộc bộ phận " + userY.DepartmentName + " Đã yêu cầu sửa chữa thiết bị " + a.DeviceName + " với tình trạng (" + a.DeviceStatus + "), vào lúc :" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + " .Vui lòng truy cập vào http://system.pte.vn để xem xét và duyệt để được sửa chữa thiết bị");          
            //    return RedirectToAction("Index", "FixRequest");
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            
            var work = new FixRequestDao().ViewDetail(id);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "Fix/" + session.UserName;
            ViewBag.userName = session.UserName;
            //SetViewBag(work.Receiver,work.Fixer);
            var listleader = new PermissionDao().GetListPermissionPRO("FixRequestLeader");
            ViewBag.listleader = listleader;
            var listfixer= new PermissionDao().GetListPermissionPRO("FixRequestFixer");
            ViewBag.listfixer = listfixer;
            return View(work);
        }
        [HttpPost]
        public ActionResult Edit(FixRequest work)
        {
            if (ModelState.IsValid)
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var dao = new FixRequestDao();
                FixRequest temp = dao.ViewDetail(work.ID);
                string maNVCreater = new UserDao().ViewDetail(temp.CreateBy).CodeID ;
                bool check1 = new PersonalDao().CheckMyNvTP(maNVCreater, session.UserID);
                //bool check2 = new PersonalGroupDao().CheckPermissionApprovedFixRequest(maNVCreater, session.UserID);
                bool result;
                if (session.UserName == temp.CreateBy)
                { result = dao.CreaterUpdate(work); }
                else
                {
                    if (session.UserName == temp.Receiver)
                     { result = dao.ReceiverUpdate(work); }
                     else
                     {
                         if (session.UserName == temp.Fixer)
                          {
                              result = dao.FixerUpdate(work);
                          }
                          else
                          { result = false; }
                     }
                    if (temp.Completed == false && work.Completed == true && ((session.UserName == temp.Receiver) || (session.UserName == temp.Fixer)))
                    {
                        new NotificationDao().Insert(temp.CreateBy, "Yêu Cầu Sửa Chữa", "Bạn có 1 yêu cầu sửa chữa đã hoàn thành với chủ đề: " + work.DeviceName, "../../FixRequest/Edit/" + work.ID, 4);       
                    }
                }
                if(check1)
                {
                    result = dao.HODUpdate(work);
                    dao.CreaterUpdate(work);
                    if(result==true)
                    {
                        new NotificationDao().Insert(temp.Receiver, "Yêu Cầu Sửa Chữa", "Bạn có 1 yêu cầu sửa chữa cần xử lý với chủ đề: " + work.DeviceName, "../../FixRequest/Edit/" + work.ID, 4); 
                    }
                }
              
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpDelete]
        public ActionResult Delete(long id)
        {
            var work = new FixRequestDao().ViewDetail(id);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (work.CreateBy == session.UserName)
            { new FixRequestDao().Delete(id); }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public JsonResult ChangeStatus(long id)
        {
            var result = new FixRequestDao().ChangeStatus(id);
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public ActionResult SendMessage(long id, string lydo)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var nguoitao = new FixRequestDao().ViewDetail(id).CreateBy;
            if (nguoitao == session.UserName)
            {
                bool kq = new FixRequestDao().ChangeStatus2(id);
                //new FixRequestDao().HistoryUpdate(id, session.UserName + " change status " + DateTime.Now);       
            }
            return RedirectToAction("Index");

        }


    }
}
