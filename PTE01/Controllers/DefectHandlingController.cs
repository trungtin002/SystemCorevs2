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
    public class DefectHandlingController : Controller
    {
        //
        // GET: /DefectHandling/

        //public ActionResult Index(string searching, int? type,int page = 1, int pageSize = 20)
        //{
        //    var dao = new DefectHandlingDao();
        //    var model = dao.GetIndex(searching, type, page, pageSize);
        //    foreach (var i in model)
        //    {
        //        i.CountTicket = dao.CountTicket(i.CreateBy);
        //    }
        //    ViewBag.searching = searching;
        //    ViewBag.type = type;

        //    ViewBag.department = new PersonalGroupDao().ListAllBP();
        //    ViewBag.emp = new PersonalDao().ListAllUser();
        //    ViewBag.device = new DefectHandlingDao().ListNameDevice();

        //    return View(model);
        //}
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.device = new DefectHandlingDao().ListNameDevice();
            return View();
        }
        [HttpPost]
        public ActionResult Create(DefectHandling entity, FixRequest fix , HttpPostedFileBase fileName)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new DefectHandlingDao().Insert(entity,fix, fileName, session.UserName, session.UserID);
            return RedirectToAction("Searching" , new { searching = model});
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var model = new DefectHandlingDao().ViewDetail(id);
            ViewBag.device = new DefectHandlingDao().ListNameDevice();
            if (model.FixRequestID.HasValue)
            {
                ViewBag.Completed = new DefectHandlingDao().CheckComplete(model.FixRequestID.Value);
            }
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(long id, DefectHandling entity, HttpPostedFileBase fileComplete)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new DefectHandlingDao().UpdateComplete(id, entity, fileComplete,session.UserID);
            return RedirectToAction("Searching", "DefectHandling");
        }
        public ActionResult DashBoard(int? boPhan, string phanXuong,  int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            var model = new DefectHandlingDao().DashBoard(boPhan, phanXuong, loaiDefect, nguoiPhatHien, nguoiKhacPhuc, trangThai, tuNgay, denNgay);
            var chart = new DefectHandlingDao().GetDefectCountByEmployee(boPhan, phanXuong, loaiDefect, nguoiPhatHien, nguoiKhacPhuc, trangThai, tuNgay, denNgay);
            ViewBag.Labels = Newtonsoft.Json.JsonConvert.SerializeObject(chart.Select(x => x.Label).ToList());
            ViewBag.Values = Newtonsoft.Json.JsonConvert.SerializeObject(chart.Select(x => x.Value).ToList());
            return View(model);
        }
        public ActionResult Searching(string searching,int? boPhan, string phanXuong, int? loaiDefect, string nguoiPhatHien, string nguoiKhacPhuc, int? trangThai, DateTime? tuNgay, DateTime? denNgay, int page = 1)
        {
            var model = new DefectHandlingDao().GetIndexSearching(searching,boPhan, phanXuong,  loaiDefect, nguoiPhatHien, nguoiKhacPhuc, trangThai, tuNgay, denNgay, page, 20);
            ViewBag.department = new PersonalGroupDao().ListAllBP();
            ViewBag.emp = new PersonalDao().ListUserOnline();
            ViewBag.device = new DefectHandlingDao().ListNameDevice();

            ViewBag.searching = searching;
            ViewBag.boPhan = boPhan;
            ViewBag.phanXuong = phanXuong;
       
            ViewBag.loaiDefect = loaiDefect;
            ViewBag.nguoiPhatHien = nguoiPhatHien;
            ViewBag.nguoiKhacPhuc = nguoiKhacPhuc;
            ViewBag.trangThai = trangThai;
            ViewBag.tuNgay = tuNgay?.ToString("yyyy-MM-dd HH:mm");
            ViewBag.denNgay = denNgay?.ToString("yyyy-MM-dd HH:mm");

            ViewBag.HasDateFilter = tuNgay.HasValue && denNgay.HasValue;
            return View(model);
        }
    }   
}
