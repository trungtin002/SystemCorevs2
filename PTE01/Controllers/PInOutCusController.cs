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
    public class PInOutCusController : Controller
    {
        //
        // GET: /PInOutCus/
        public ActionResult Index(string searching,long? dep, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new PInOutCustomerDao().GetAll(searching,dep, page, pageSize);
            ViewBag.listdep = new PersonalGroupDao().ListAllBP1();
            ViewBag.SearchString = searching;
            ViewBag.dep = dep;
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(PInOutCustomer model, List<DetailPInOutCus> listCus, HttpPostedFileBase image )
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var result = new PInOutCustomerDao().Insert(model, session.UserID,image);
            if(result > 0)
            {
                new DetailPInOutCusDao().Insert(result, listCus);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Không thành công";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        public ActionResult Edit(long id)
        {
            var model = new PInOutCustomerDao().Find(id);
            var listCus1 = new DetailPInOutCusDao().GetAllPID1(id);
            foreach(var item in listCus1)
            {
                item.ComfirmInName = new PersonalDao().ViewDetail(item.ComfirmInBy).Name;
                item.ComfirmOutName = new PersonalDao().ViewDetail(item.ComfirmOutBy).Name;
            }
            ViewBag.listCus1 = listCus1;
            var listCus = new DetailPInOutCusDao().GetAllPID(id);
            ViewBag.listCus = listCus;
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(PInOutCustomer item, List<DetailPInOutCus> listCus)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new PInOutCustomerDao().Find(item.ID);
            if(model.CreateBy == session.UserID)
            {
                new PInOutCustomerDao().Update(item, listCus);              
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return RedirectToAction("Index");
        }
        public ActionResult UpdateDetail(long id, DetailPInOutCusUpdate item)
        {
            new DetailPInOutCusDao().Update(id, item);
            return Redirect(Session["CurrentLink"].ToString());
        }
        public ActionResult Report(string searching, long? type, DateTime? fromdate, DateTime? todate, int page = 1, int pageSize = 40)
        {
            var report = new PInOutCustomerDao().Report(searching,type,fromdate, todate, page, pageSize);
            foreach (var item in report)
            {
                item.TimeInReal = new DetailPInOutCusDao().FindId(item.ID).InTimeReal;
                item.TimeOutReal = new DetailPInOutCusDao().FindId(item.ID).OutTimeReal;
            }
            ViewBag.listdep  = new PersonalGroupDao().ListAllBP1();
            ViewBag.searching = searching;
            ViewBag.type = type;
            ViewBag.fromdate = fromdate;
            ViewBag.todate = todate;
            ViewBag.CountTotal = new PInOutCustomerDao().CountTotal(fromdate, todate);
            ViewBag.CountViolate = new PInOutCustomerDao().CountViolate(fromdate, todate);
            //ViewBag.CountViolate1 = new PInOutCustomerDao().CountViolate1(fromdate, todate);
            ViewBag.CountIsNullCheckIn = new PInOutCustomerDao().CountIsNullCheckIn(fromdate, todate);
            ViewBag.CountPurpose = new PInOutCustomerDao().CountPurpose(fromdate, todate);
            return View(report);
        }
        public ActionResult Comfirm(string idCard,string searching , DateTime? date)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            if( date == null) date = DateTime.Now;
            var model = new PInOutCustomerDao().GetListComfirm(idCard,searching, date);
            foreach(var item in model)
            {
                try
                {
                    item.CountBack = new PInOutCustomerDao().CountIsBack(item.PID) + 1;
                    item.TimeInReal = new DetailPInOutCusDao().FindId(item.ID).InTimeReal;
                    item.TimeOutReal = new DetailPInOutCusDao().FindId(item.ID).OutTimeReal;
                    
                }
                catch {}
            }
            ViewBag.searching = searching;
            ViewBag.date = date;
            ViewBag.IDCard = model.FirstOrDefault(x=>x.IDCard == searching);
            
            return View(model);
        }
        [HttpGet]
        public ActionResult DetailComfirm(long id)
        {
            var model = new PInOutCustomerDao().ViewComfirm(id);
            var detail = new DetailPInOutCusDao().GetAllPID(id);
            ViewBag.listCus = detail;
            return View(model);
        }
        public ActionResult ApproveTBP(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new PInOutCustomerDao().Find(id);
            var user = new PersonalDao().ViewDetail(session.UserID);
            var checkTBP = new PersonalGroupDao().ViewDetail(user.GroupID);
            if (session.UserID == checkTBP.Sep2)
            {
                new PInOutCustomerDao().ApproveTBP(session.UserName, id, type);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0: Không có quyền thao tác này";
            }
            return Json(new
            {
                status = true
            });
        }
        public ActionResult ApproveTBPNote(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new PInOutCustomerDao().Find(id);
            var user = new PersonalDao().ViewDetail(session.UserID);
            var checkTBP = new PersonalGroupDao().ViewDetail(user.GroupID);
            if (session.UserID == checkTBP.Sep2)
            {
                new PInOutCustomerDao().ApproveTBPNote(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0: Không có quyền thao tác này";
            }
            return View();
        }
        public ActionResult CheckIn(long id, string idCard, DetailPInOutCusUpdate item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            new DetailPInOutCusDao().CheckIn(id,session.UserName, idCard);
            new DetailPInOutCusDao().Update(id, item);
            TempData["SuccessMessage"] = " Xác nhận vào thành công";
            return RedirectToAction("Comfirm");
        }
        public ActionResult CheckOut(string idCard)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            new DetailPInOutCusDao().CheckOut(idCard, session.UserName);
            TempData["SuccessMessage"] = " Xác nhận ra thành công";

            return RedirectToAction("Comfirm");
        }
    }
}
