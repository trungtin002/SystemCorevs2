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
    public class Mold1Controller : Controller
    {
        //
        // GET: /Mold/

        public ActionResult Index(string searching,int? type, DateTime? selectDate, int page = 1, int pageSize = 20)
        {
            var model = new Mold1Dao().GetMolds(searching,type,selectDate, page, pageSize);
            ViewBag.Search = searching;ViewBag.Type = type; ViewBag.selectDate = selectDate;
            return View(model);
        }
        public ActionResult Create()
        {
            var cus = new CRMCustomerDao().ListAll();
            ViewBag.Cus = cus.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var item = new ItemDao().ListNameMold();
            ViewBag.Item = item.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text =x.ID + " - " + x.Name
            });
            return View();
        }
        [HttpPost]
        public ActionResult Create(Mold1 mold, List<MoldAndProductCreate> Products)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                var mold1 = new Mold1Dao().Insert(mold, session.UserID);
                new MoldAndProductDao().Insert(mold1, Products);
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Index");
            }
            
        }
        public ActionResult Detail(string id)
        {
            var cus = new CRMCustomerDao().ListAll();
            ViewBag.Cus = cus.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var item = new ItemDao().ListNameMold();
            ViewBag.Item = item.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.ID + " - " + x.Name
            });
            var Items = new MoldAndProductDao().GetList(id);
            ViewBag.Items = Items;
            ViewBag.Items1 = Items.Select(x => new SelectListItem
            {
                Value = x.ItemID,
                Text = x.ItemID + " - " + x.ItemName
            }).ToList();
            ViewBag.id = id;    
            var model = new Mold1Dao().GetMold(id);

            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(string id, Mold1 mold, List<MoldAndProductCreate> Products)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                var model = new Mold1Dao().Update(mold, id, session.UserName);

               
                    new MoldAndProductDao().Update(id, Products);
                
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Detail", new { id = id });
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Detail", new { id = id });
            }
        }
        [HttpPost]
        public ActionResult CreateM(MoldMaintenance mold, int? ShotOld)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                new MoldMaintenanceDao().Insert(mold, session.UserID);
                new Mold1Dao().ResetShot(mold.MoldID, ShotOld);
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
        }
        [HttpGet]
        public ActionResult CreateM(string moldID)
        {
            if (!string.IsNullOrEmpty(moldID))
            {
                ViewBag.Mold = new Mold1Dao().GetMold(moldID);
            }
            return PartialView("_CreateM");
        }
        [HttpGet]
        public ActionResult CreateR()
        {
            return PartialView("_CreateR");
        }
        [HttpPost]
        public ActionResult CreateR(MoldRepair mold, HttpPostedFileBase fileBase)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                new MoldRepairDao().Insert(mold, session.UserID, fileBase);
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Index");
                
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
            
        }
        [HttpGet]
        public ActionResult Maintenance(bool? isPartial, string moldID, int page = 1, int pageSize = 10)
        {

            var model = new MoldMaintenanceDao().GetAllMold(moldID, page, pageSize);
            ViewBag.isPartial = isPartial ?? false;
            ViewBag.moldID = moldID;
            return View(model);
        }
        [HttpGet]
        public ActionResult DetailM(long id)
        {
            var main = new MoldMaintenanceDao().FindId(id);
            return PartialView("_DetailM", main);
        }
        public ActionResult Repair(bool? isPartial, string moldID, int page = 1, int pageSize = 10)
        {
            var model = new MoldRepairDao().GetAllRepair(moldID, page, pageSize);
            ViewBag.isPartial = isPartial ?? false;
            ViewBag.moldID = moldID;
            return View(model);
        }
        [HttpGet]
        public ActionResult DetailR(long id)
        {
            var main = new MoldRepairDao().Find(id);
            return PartialView("_DetailR", main);
        }
        [HttpPost]
        public ActionResult UpdateR(MoldRepair mold, HttpPostedFileBase fileRepair)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                new MoldRepairDao().Update(mold, session.UserID, fileRepair);
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
           
        }
        [HttpPost]
        public ActionResult UpdateM(MoldMaintenanceUpdate mold)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                new MoldMaintenanceDao().Update(mold, session.UserID);
                TempData["Message"] = "1:Thao tác thành công";
                return RedirectToAction("Detail", new { id = mold.MoldID });

            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Detail", new { id = mold.MoldID });
            }
           
        }
        [HttpPost]
        public ActionResult LoadItem()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("LoadMoldItem", session.UserName);
            if (check)
            {
                var loadItem = new Mold1Dao().LoadQtyShot();
                if (!loadItem)
                {
                    TempData["Message"] = "0:Đã tải dữ liệu lên!!";
                }
                else
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
               
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return RedirectToAction("Index");
            }
                
        }
        public ActionResult HisShot(bool? isPartial, string moldID)
        {
            ViewBag.isPartial = isPartial ?? false;
            ViewBag.moldID = moldID;
            var model = new MoldHisShotDao().GetAllHis(moldID);
            return View(model);
        }
        [HttpGet]
        public ActionResult Report(long? cusID, DateTime? selectDate)
        {

            var model = new Mold1Dao().Report(cusID, selectDate);
            ViewBag.cusID = cusID.ToString();  
            var cus = new CRMCustomerDao().ListAll();
            ViewBag.Cus = cus.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            ViewBag.selectDate = selectDate;    
            return View(model);
        }
        [HttpPost]
        public JsonResult FindFullNameVT(string name)
        {
            var model = new ItemDao().FindFullName(name).ToList();
            return Json(new { status = model }, JsonRequestBehavior.AllowGet);
        }
    }
}
