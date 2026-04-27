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
using iTextSharp.text;
using System.Web.UI;

namespace PTE01.Controllers
{
    public class TicketITController : BaseController
    {

        public ActionResult Index(string searchString, string loaitk,string status, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;       
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var supporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
            var model = new TicketITDao().ViewListPage(searchString,loaitk,status,page,pageSize);
            foreach(var item in model)
            {
                item.SupporterImg = new PersonalDao().GetImg(item.Supporter);
            }    
            ViewBag.SearchString = searchString;
            ViewBag.loaitk = loaitk;
            ViewBag.Status = status;
            ViewBag.supporter = supporter;
            return View(model);
        }
         [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "TicketIT/" + session.UserID;
            ViewBag.nguoitao = new PersonalDao().ViewDetail(session.UserID);
            return View();
        }
        public ActionResult Report1(int? thang, int? nam)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            try
            {            
                var supporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
                if (supporter)
                {
                    var model = new TicketITDao().Report1(thang.Value, nam.Value);
                    ViewBag.report1 = model;
                }
                else
                {
                    ViewBag.report1 = null;
                }
            }
            catch
            {
                ViewBag.report1 = null;
            }
            ViewBag.thang = thang;
            ViewBag.nam = nam;
            return View();
        }

        public ActionResult Create(TicketIT a)
        {            
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];          
            long id =new TicketITDao().Insert(a,session.UserID);
            if(id>0)
            { TempData["Message"] = "1:Lưu thành công"; }
            else { TempData["Message"] = "0:Lưu thất bại"; }

            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            
            var work = new TicketITDao().ViewDetail(id);
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "TicketIT/" + session.UserID;
            var supporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
            ViewBag.Supporter = supporter;
            return View(work);
        }
        [HttpPost]
        public ActionResult EditC(TicketIT work)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new TicketITDao().ViewDetail(work.ID);
            if (detail.CreateBy == session.UserID)
            {
                string ketqua = new TicketITDao().CreaterUpdate(work, session.UserID);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            } 
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult EditS(TicketIT work)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var supporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
            if (supporter)
            {
                string ketqua = new TicketITDao().SupporterUpdate(work, session.UserID);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            return Redirect(Session["CurrentLink"].ToString());
        }

        [HttpPost]
        public ActionResult UpdateSupporter(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var ISsupporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
            if(ISsupporter)
            {
              string ketqua = new TicketITDao().SupporterTicked(id,session.UserID);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không nằm trong danh sách Supporter";
            }
           
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult UpdateRequestType(long id,string loai)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var ISsupporter = new PermissionDao().CheckPermissionPRO("TicketITSupporter", session.UserID);
            if (ISsupporter)
            {
                string ketqua = new TicketITDao().UpdateRequestType(id, loai);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không nằm trong danh sách Supporter";
            }

            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult CreaterCancel(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new TicketITDao().ViewDetail(id);
            if (detail.CreateBy == session.UserID)
            {
                string ketqua = new TicketITDao().CreaterCancel(id, session.UserID);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không phải là người tạo yêu cầu";
            }

            return Json(new
            {
                status = true
            });
        }



    }
}
