using Model.Code;
using Model.Dao;
using Model.EF;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class CILScheduleController : Controller
    {
        [HttpPost]
        public ActionResult CreateSetPlan(int month, int year, long DeviceId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                
                var model = new CILScheduleDao().Create(month,year,DeviceId,session.UserName);
                if (model)
                {
                    return RedirectToAction("SetPlan", "CILSchedule", new { DeviceId = DeviceId, month = month, year = year});
                }
                else
                {
                    TempData["Message"] = "0:Thời gian này đã được tạo trước đó";
                    return RedirectToAction("SetupCIL", "CILSetUp", new { id = DeviceId });
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("SetupCIL", "CILSetUp", new { id = DeviceId });
            }
        }
        [HttpGet]
        public ActionResult SetPlan(long DeviceId, int month, int year)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            ViewBag.Month = month; ViewBag.Year = year; ViewBag.DeviceId = DeviceId;
            var session = (UserLogin)(Session[CommonConstants.USER_SESSION]);
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                var model = new CILScheduleDao().ViewPlan(DeviceId, month, year);
                return View(model);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("SetUp", "CILSetUp");
            }
        }
        [HttpPost]
        public ActionResult UpdatePlan(int type,long setId, int? month, int? year)
        {
            var model = new  CILScheduleDao().UpdatePlan(type,setId,month,year);
            return Json(new
            { status = true });
        }
        [HttpGet]
        public ActionResult ViewWorkPlan(long id)
        {
            var model = new CILScheduleDao().ViewWorkPlan(id);
            return PartialView("_PerformTask", model);
        }
        [HttpPost]
        public ActionResult StartTime(long id)
        {
            var session = (UserLogin)(Session[CommonConstants.USER_SESSION]);
            var model = new CILScheduleDao().StartTime(id, session.UserName);
            return Json(new
            {
                status = true,
                startTime = model?.ToString("HH:mm")
            });
        }
        [HttpPost]
        public ActionResult EndTime(long id)
        {
            var model = new CILScheduleDao().EndTime(id);
            return Json(new
            {
                status = true,
                endTime = model?.ToString("HH:mm")
            });
        }
        [HttpPost]
        public ActionResult CreateResult(long id, string result)
        {
            var model = new CILScheduleDao().Result(id, result);
            if (model){ TempData["Message"] = "1:Lưu thành công"; }
            else { TempData["Message"] = "0:Thiếu thực hiện"; }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult UpdateSchedule(long setId, string actionDate)
        {
            var session = (UserLogin)(Session[CommonConstants.USER_SESSION]);
            DateTime dateTime = DateTime.Parse(actionDate);
            var model = new CILScheduleDao().UpdateSchedule(setId, dateTime, session.UserName);
            return Json(new
            {
                status = true,
            });
        }
    }
}
