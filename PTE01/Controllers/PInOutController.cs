using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Dao;
using PagedList;
using Model.Code;
using Model.EF;
using Model.View;
using ShopOnline1.Areas.Admin.Controllers;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace PTE01.Controllers
{
    public class PInOutController : BaseController
    {
        public void SetViewBag2(string selectedId)
        {
            var dao = new PersonalDao();
            ViewBag.PerID = new SelectList(dao.ListAllUser(true), "UserName", "FullName", selectedId);
        }
        public void SetViewBagFactory(string selectedID)
        {
            var factory = new FactoryDao();
            ViewBag.Factory = new SelectList(factory.ListAllFactory(),"Id","NameFactory",selectedID);
        }
        public ActionResult Index(string searchString, string types, DateTime? fromdate, DateTime? todate, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
             var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkviewall = new PermissionDao().CheckPermissionPRO("ViewAllPInOut", session.UserName);
            var dao = new PInOutDao();
            IEnumerable<PInOut1> model = null;
            string mavn = new UserDao().ViewDetail(session.UserName).CodeID;
            model = dao.ViewListPage(searchString, page, pageSize,session.UserName, mavn,checkviewall, types, fromdate, todate);
            foreach (var item in model)
            {                
                item.Image1 = new UserDao().GetImage(item.CreateBy);
                item.Image2 = new PersonalDao().ViewDetail(item.PerID).Image;
                item.ToPlace1 =item.Type1 !=null? new FactoryDao().ViewDetail(item.Type1).NameFactory:"" ;
                item.FromPlace =item.FromTo != null ? new FactoryDao().ViewDetail(item.FromTo).NameFactory:"" ;
            }
            ViewBag.SearchString = searchString;
            ViewBag.Type = types;
            ViewBag.Fromdate = fromdate != null ? fromdate.Value.ToString("MM/dd/yyyy") : null;
            ViewBag.ToDate =todate !=null ? todate.Value.ToString("MM/dd/yyyy") : null;
            return View(model);
        }
        [HttpGet]
        public ActionResult ViewReport(string searchString,DateTime? fromDate, DateTime? toDate, string type, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkviewall = new PermissionDao().CheckPermissionPRO("ViewAllPInOut", session.UserName);
            var dao = new DetailPInOutDao();
            IEnumerable<DePInOut4> model = null;
            model = dao.ViewReport(searchString, type, page, pageSize, fromDate, toDate);
            if (model != null)
            {
                foreach (var item in model)
                {
                    item.Image2 = new PersonalDao().ViewDetail(item.PerID).Image;
                    item.PerName = new PersonalDao().ViewDetail(item.PerID).Name;
                    item.DepID = new PersonalDao().ViewDetail(item.PerID).GroupID;
                    item.DepName = new PersonalGroupDao().ViewDetail(item.DepID).Name;
                }
            }
            ViewBag.SearchString = searchString;
            ViewBag.Type = type;
            ViewBag.Fromdate = fromDate;
            ViewBag.ToDate = toDate;
            return View(model);
        }
        [HttpGet]
        public ActionResult Report(DateTime? fromDate, DateTime? toDate)
         {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkviewall = new PermissionDao().CheckPermissionPRO("ViewAllPInOut", session.UserName);
            var dao = new PInOutDao();
            string mavn = new UserDao().ViewDetail(session.UserName).CodeID;
            object model = dao.ViewAll(fromDate,toDate);
            ViewBag.FromDate = fromDate !=null ? fromDate : null;
            return View(model);
        }
        [HttpGet]
        public ActionResult CheckIn(string idtag, int page = 1, int pageSize = 5)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new PInOutDao();
            var dao2 = new DetailPInOutDao();
            IEnumerable<PInOut3> model = null;
            model = dao.ViewListWithTag(idtag,page,pageSize);
            if (model != null)
            {
                foreach (var item in model)
                {
                    item.Image1 = new PersonalDao().ViewDetail(item.PerID).Image;
                    item.detail= dao2.ViewList(item.ID).ToList();
                }
            }
            ViewBag.idtag = idtag;
            //ViewBag.listitem = model;
            return View(model);
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "HH/" + session.UserName;
            SetViewBag2("");
            SetViewBagFactory("");
            return View();
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "HH/" + session.UserName;
            var item = new PInOutDao().ViewDetail(id);
            var item2 = new PInOut2(item);
            ViewBag.detail = new DetailPInOutDao().ListID(id);
            SetViewBag2(item.PerID);
            SetViewBagFactory(item.PerID);
            return View(item2);

        }
        [HttpPost]
        public ActionResult Edit(PInOut2 item)
        {
             if (ModelState.IsValid)
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var nguoitao= new PInOutDao().ViewDetail(item.ID).CreateBy;
                var check = new PermissionDao().CheckPermissionPRO("EditPInOutNote", session.UserName);
                 
                if (nguoitao == session.UserName || session.UserName == "admin")
                {
                    var dao = new PInOutDao();
                    var result = dao.Update(item);                  
                }
                 if(check)
                 {
                     var dao = new PInOutDao();
                     var result = dao.UpdateNote(item);
                 }
               return Redirect(Session["CurrentLink"].ToString());
            }
             return View("Index");
            }
        public JsonResult Approval(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new PInOutDao();
           // var nguoitao = dao.ViewDetail(id).CreateBy;
            var nguoira = dao.ViewDetail(id).PerID;
          
            var checkTBP = new UserDao().AppovalIO2(session.UserName, nguoira);
            var check = new PermissionDao().CheckPermissionPRO("ApprovalInOut", session.UserName);
            if (checkTBP == true || check==true)
            {                
                    var result = dao.Approval(id,session.UserName);
                    return Json(new
                    {
                        status = result
                    });
            }
            else { return null; }
        }
        public JsonResult Delete(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new PInOutDao();
            var nguoitao = dao.ViewDetail(id).CreateBy;
            var checkTBP = new UserDao().GetHODUser(session.UserName, nguoitao);
            var check = new PermissionDao().CheckPermissionPRO("ApprovalInOut", session.UserName);
            if (checkTBP==true  || check==true)
            {
                var result = dao.Delete(id, session.UserName);
                return Json(new
                {
                    status = result
                });
            }
            else 
            {
                if (nguoitao == session.UserName && dao.ViewDetail(id).Approval==false)
                {
                    var result = dao.Delete(id, session.UserName);
                    return Json(new
                    {
                        status = result
                    });
                }
                else
                {
                    return null;
                }
                
            }
        }
        [HttpPost]
        public ActionResult Create(PInOut2 work)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            work.CreateBy = session.UserName;
            new PInOutDao().Insert(work);
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult CreateDetail(string id, string type,string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("BVCheckInOut", session.UserName);
            var result = false;
            if (check)
            {
                var item = new DetailPInOut();
                item.BV = session.UserName;
                item.ID = Convert.ToInt64(id);
                item.Location = "";
                item.Note = note;
                item.Time = DateTime.Now;
                item.Type = Convert.ToInt16(type);
                result = new DetailPInOutDao().Insert(item);
            }
            return Json(new
            {
                status = result
            });
            
        }
        [HttpPost]
        public ActionResult ExportExcel(DateTime fromDate, DateTime toDate)
        {
            var model = new PInOutDao().ViewAll(fromDate, toDate);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Report Ra Vào");

                // Header
                ws.Cells["A1"].Value = "Báo cáo Ra Vào Cổng Nhân Viên";
                ws.Cells["A1:D1"].Merge = true;
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;

                ws.Cells["A2"].Value = $"Từ ngày: {fromDate:dd/MM/yyyy} - Đến ngày: {toDate:dd/MM/yyyy}";

                // Tiêu đề cột
                ws.Cells["A4"].Value = "Loại thống kê";
                ws.Cells["B4"].Value = "Số lượng";

                ws.Row(4).Style.Font.Bold = true;
                ws.Row(4).Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Row(4).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                int row = 5;

                ws.Cells[row, 1].Value = "Tổng số phiếu";
                ws.Cells[row++, 2].Value = model.Total;

                ws.Cells[row, 1].Value = "Không mang hàng theo";
                ws.Cells[row++, 2].Value = model.NotGoods;

                ws.Cells[row, 1].Value = "Có mang hàng theo";
                ws.Cells[row++, 2].Value = model.Goods;

                ws.Cells[row, 1].Value = "Có mang hàng về";
                ws.Cells[row++, 2].Value = model.CountHaveGoods;

                ws.Cells[row, 1].Value = "Không mang hàng về";
                ws.Cells[row++, 2].Value = model.CountNotGoods;

                ws.Cells[row, 1].Value = "Ra không quay lại";
                ws.Cells[row++, 2].Value = model.CountNotBack;

                ws.Cells[row, 1].Value = "Ra có quay lại";
                ws.Cells[row++, 2].Value = model.CountBack;

                ws.Cells[row, 1].Value = "Đi nơi khác";
                ws.Cells[row++, 2].Value = model.CountOther;

                ws.Cells[row, 1].Value = "Lý do cá nhân";
                ws.Cells[row++, 2].Value = model.CountReason;

                ws.Cells[row, 1].Value = "Trong khu vực HP";
                ws.Cells[row++, 2].Value = model.CountHP;

                ws.Cells[row, 1].Value = "Trong khu vực LH";
                ws.Cells[row++, 2].Value = model.CountLH;

                ws.Cells[row, 1].Value = "Giữa HP và LH";
                ws.Cells[row++, 2].Value = model.CountHPLH;

                ws.Cells[row, 1].Value = "Cảnh báo bất thường";
                ws.Cells[row++, 2].Value = model.CountWarning;

                ws.Cells[row, 1].Value = "Cảnh báo bất thường (có hàng)";
                ws.Cells[row++, 2].Value = model.CountWarGoods;

                // Autofit
                ws.Cells[1, 1, row, 2].AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string fileName = $"BaoCaoRaVao_{DateTime.Now:yyyyMMdd}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}
