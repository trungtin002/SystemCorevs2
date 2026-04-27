using iTextSharp.text;
using iTextSharp.text.pdf.parser;
using Model.Code;
using Model.Dao;
using Model.EF;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace PTE01.Controllers
{
    public class CILDeviceController : BaseController
    {
        //
        // GET: /CILDevice/

        public ActionResult Index(string searchString, string type, string type1, int page = 1, int pageSize = 10)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);

            if (quyen)
            {
                var model = new CILDeviceDao().GetAll(searchString, type, type1, page, pageSize);
                var checkResults = new Dictionary<long, bool>();

                foreach (var item in model)
                {
                    var check = new CILDeviceDao().CheckApp(item.Id);
                    checkResults[item.Id] = check;
                }
                ViewBag.Type = type;
                ViewBag.Type1 = type1;
                ViewBag.CheckMap = checkResults;
                ViewBag.Type = type;
                ViewBag.SearchString = searchString;


                return View(model);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpPost]
        public ActionResult Create(CILDevice a, HttpPostedFileBase fileCIL)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                long id = new CILDeviceDao().Insert(a, session.UserID, fileCIL);
                if (id > 0)
                { TempData["Message"] = "1:Lưu thành công"; }
                else { TempData["Message"] = "0:Thiết bị đã được tạo"; }
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "CILDevice");
            }

        }
        [HttpGet]
        public ActionResult Detail(long id)
        {
            var session = (UserLogin)Session[(CommonConstants.USER_SESSION)];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                var device = new CILDeviceDao().FindID(id);
                if (device == null)
                    return HttpNotFound();
                return PartialView("_DetailDevice", device);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "CILDevice");
            }

        }
        [HttpPost]
        public ActionResult Edit(CILDevice device, HttpPostedFileBase fileCIL)
        {
            
            string ketqua = new CILDeviceDao().Edit(device, fileCIL);
            if (ketqua == "error")
            {
                TempData["Message"] = "0:Thất bại";
            }
            else
            {
                TempData["Message"] = "1:Thành công";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Maintenance(string searchString, DateTime? targetDate, string type, string type1, int page = 1, int pageSize = 20)
        {
            targetDate = targetDate != null ? targetDate : DateTime.Now;
            var model = new CILDeviceDao().GetAllM(searchString, targetDate, type, type1, page, pageSize);
            ViewBag.SearchString = searchString;
            ViewBag.Type = type;
            ViewBag.Type1 = type1;
            ViewBag.TargetDate = targetDate.Value.ToString("MM/dd/yyyy");
            return View(model);

        }
        [HttpGet]
        public ActionResult ReportByMachine(long id, int? month, int? year)
        {
            ViewBag.Id = id; ViewBag.Month = month; ViewBag.Year = year;
            var device = new CILDeviceDao().FindID(id);
            ViewBag.DeviceName = device.DeviceName;
            var model = new CILScheduleDao().ReportByMachine(id, month, year);
            var totalByDay = new CILScheduleDao().GetTotalTimeByDay(model);
            ViewBag.TotalByDay = totalByDay;
            var totalByDayRT = new CILScheduleDao().GetTotalRealTimeByDay(model);
            ViewBag.TotalByDayRT = totalByDayRT;

            return View(model);
        }
        [HttpGet]
        public ActionResult SumaryReport(DateTime? fromDate, DateTime? toDate, string line, string fatory, string device, int page = 1, int pageSize = 20)
        {
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate; ViewBag.Line = line; ViewBag.Fatory = fatory; ViewBag.Device = device;
            ViewBag.Devices = new CILDeviceDao().GetCILDevices();

            var model = new CILScheduleDao().SumaryReport(fromDate, toDate, line, fatory, device, page, pageSize);
            return View(model);
        }

    }
}
