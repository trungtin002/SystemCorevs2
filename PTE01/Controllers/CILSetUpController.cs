using iTextSharp.text;
using iTextSharp.text.pdf.security;
using Model.Code;
using Model.Dao;
using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class CILSetUpController : Controller
    {
        public CILSetUpController() 
        {
            var methodNames = new List<string> { "Tay", "Thị giác", "Thính giác", "Khứu giác" };

            var method = methodNames
                .Select(x => new SelectListItem { Text = x, Value = x })
                .ToList();

            ViewBag.Method = method;

            var toolNames = new List<string>
                {
                    "Giẻ lau", "Lục giác", "Cờ lê", "Bàn chải sắt", "Cọ vệ sinh",
                    "Đồng hồ bấm giờ", "Thước level", "Búa", "Nhiệt kế", "Thước dây",
                    "Đồng hồ đo tốc độ", "Trắc vi kế", "Thước kẹp", "Súng bơm mỡ", "Bình châm dầu",
                    "Thước lá", "Súng bắn nhiệt", "Đồng hồ áp suất", "Vôn kế", "Hút bụi",
                    "Cọ", "Chổi lông gà", "Đầu taro"
                };

            var toolList = toolNames
                .Select(x => new SelectListItem { Text = x, Value = x })
                .ToList();

            ViewBag.Tools = toolList;
        }
        [HttpGet]
        public ActionResult SetUpCIL(long id)
        {
            var session = (UserLogin)Session[(CommonConstants.USER_SESSION)];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            var model = new CILDeviceDao();
            if (quyen)
            {
                var setUp = new CILSetUpDao().getAllDevcie(id);
                var device = model.FindID(id);
                ViewBag.Device = device;
                ViewBag.DeviceID = device.Id;
                ViewBag.SetUp = setUp.Count();
                var checkApp1 = setUp.Where(x=>!x.Approve1).ToList();
                ViewBag.CheckApp1 = checkApp1;
                var checkApp2 = setUp.Where(x =>!x.Approve2).ToList();
                ViewBag.CheckApp2 = checkApp2;

                var first = setUp.LastOrDefault();
                if (first != null)
                {
                    ViewBag.ApproveUser1 = first.ApproveUser1;
                    ViewBag.ApproveDate1 = first.ApproveDate1?.ToString("dd/MM/yyyy");
                    ViewBag.ApproveUser2 = first.ApproveUser2;
                    ViewBag.ApproveDate2 = first.ApproveDate2?.ToString("dd/MM/yyyy");
                }
                return View(setUp);
            }
            else
            {
                TempData["Message"] = "0:Trang này không tồn tại";
                return RedirectToAction("Index", "Home");
            }
            

        }
        [HttpGet]
        public ActionResult CreateSetCIL(long id)
        {
            var model = new CILSetUp();
            model.DeviceId = id;

            return PartialView("_createSetUpCIL", model);
        }
        [HttpPost]
        public ActionResult Insert(CILSetUp model, HttpPostedFileBase fileOPL)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                long id = new CILSetUpDao().Create(model, session.UserID, fileOPL);
                var setUp = new CILSetUpDao().FindId(id);
                if (id > 0)
                { TempData["Message"] = "1:Lưu thành công"; }
                else { TempData["Message"] = "0:Lưu thất bại"; }
                return RedirectToAction("SetUpCIL", "CILSetUp", new { id = setUp.DeviceId });
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "CILDevice");
            }
        }
        [HttpPost]
        public ActionResult Delete(long id)
        {
            var session = (UserLogin)Session[(CommonConstants.USER_SESSION)];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            if (quyen)
            {
                var setUp = new CILSetUpDao().Delete(id);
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
            var setUp = new CILSetUpDao().FindId(id);
            return PartialView("_DetailSetUp", setUp);
        }
        [HttpPost]
        public ActionResult Edit(CILSetUp model, long id, HttpPostedFileBase fileOPL)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("CIL", session.UserName);
            var setUp = new CILSetUpDao().FindId(id);
            if (quyen)
            {
                var result = new CILSetUpDao().Edit(id, model, fileOPL, session.UserName);
                if (result)
                {
                    TempData["Message"] = "1:Lưu thành công";
                }
                else { TempData["Message"] = "0:Lưu thất bại"; }
                return RedirectToAction("SetUpCIL", "CILSetUp", new { id = setUp.DeviceId });
            }
            else
            {
                return RedirectToAction("Index", "CILDevice");
            }
        }
        [HttpPost]
        public ActionResult ApproveAllSetUp(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            var quyen1 = new PermissionDao().CheckPermissionPRO("CILApprove1", session.UserName);
            var quyen2 = new PermissionDao().CheckPermissionPRO("CILApprove2", session.UserName);
           

            var dao = new CILSetUpDao();
            var list = dao.getAll().Where(x => x.DeviceId == id).ToList();

            foreach (var item in list)
            {
                if (quyen1 && item.Approve1 != true)
                {
                    if (!quyen1)
                    {
                        TempData["Message"] = "0:Không có quyền duyệt";
                        return RedirectToAction("Index", "Home");
                    }
                    item.Approve1 = true;
                    item.ApproveUser1 = session.UserName;
                    item.ApproveDate1 = DateTime.Now;
                    dao.ApproveSetUp(item);
                }
                else if (quyen2 && item.Approve2 != true)
                {
                    if (!quyen2)
                    {
                        TempData["Message"] = "0:Không có quyền duyệt";
                        return RedirectToAction("Index", "Home");
                    }
                    item.Approve2 = true;
                    item.ApproveUser2 = session.UserName;
                    item.ApproveDate2 = DateTime.Now;
                    dao.ApproveSetUp(item);
                }
            }
            
            TempData["Message"] = "1:Duyệt thành công!";
            return View();
        }
        [HttpGet]
        public ActionResult MainenancePlan(long DeviceId, DateTime? actionDate)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            if (actionDate.HasValue && actionDate.Value > DateTime.Now)
            {
                TempData["Message"] = "0:Thời gian không hợp lệ";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.DeviceId = DeviceId; 
            ViewBag.ActionDate = actionDate;
            var model = new CILScheduleDao().ViewWorkPlan(DeviceId,actionDate);
            return View(model);
        }
    }
}
