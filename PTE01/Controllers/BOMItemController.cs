using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.ERP;
using Model.View;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;
using PagedList;

namespace PTE01.Controllers
{
    public class BOMItemController : BaseController
    {
        //lấy tên khuôn
        public ActionResult CreateRequestExtension(string BOM, int suffix)
        {
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            var Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            var Mold = new eItemDao().GetMold(itemBom.Uf_Mold);
            var ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            var wc = new wc_mstDao().ViewDetail(item.BOMOperation.FirstOrDefault(x => x.oper_num == 10)?.wc).Uf_ClampingForce;
            var BOMApp = new BOMApproveDao().ViewDetailVer(BOM, suffix);
            ViewBag.Time = Time;
            ViewBag.Item = itemBom;
            ViewBag.Mold = Mold;
            ViewBag.ItemSys = ItemSys;
            ViewBag.wc = wc;
            ViewBag.BOMApp = BOMApp;
            return View(item);
        }
        //thêm file gia công hàng mẫu
        [HttpPost]
        public ActionResult RequestExtension(string BOM, int suffix, DateTime StartDate, DateTime EndDate, string reason, HttpPostedFileBase fileResult)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new BOMApprove { BOMID = BOM, Suffix = suffix, Type = 0, StartDate = StartDate, EndDate = EndDate, RequestNote = reason, CreateBy = session.UserName, CreateDate = DateTime.Now };
            if (new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName))
            {
                item.RDApprove = null;
                item.RDApproveDate = DateTime.Now;
                item.RDAppoveNote = "Auto Approve";
            }
            new BOMApproveDao().Insert(item, fileResult);
            return RedirectToAction("ListRequest", "BOMItem");
        }
        [HttpGet]
        public ActionResult ListRequest(string searchString, int type = -1, int page = 1, int pagesize = 30)
        {
            var model = new BOMApproveDao().ListRequest(searchString, type, page, pagesize);
            ViewBag.searchString = searchString;
            ViewBag.type = type;
            return View(model);
        }
        //View xem chi tiết yêu cầu gia hạn BOM
        public ActionResult ViewRequestVersion(int ID)
        {
            var BOM = new BOMApproveDao().ViewByID(ID);
            bool isApprove = new BOMApproveDao().IsApproved(BOM.BOMID, BOM.Suffix, BOM.ID);
            var item = new FullBOMApprove().GetDetail(BOM.BOMID, BOM.Suffix);
            var previous = new FullBOMApprove().GetDetail(BOM.BOMID, BOM.Suffix - 1);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            var itemBomP = previous?.BOM != null
                ? new eItemDao().ViewDetail1(previous.BOM.item)
                : null;
            ViewBag.Previous = previous;
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM.BOMID, BOM.Suffix);
            ViewBag.Item = itemBom;
            ViewBag.ItemP = itemBomP;
            ViewBag.Mold = new eItemDao().GetMold(itemBom.Uf_Mold);
            ViewBag.NameMoldP = previous?.BOM != null ? new eItemDao().ViewDetail1(itemBomP.item).item : null;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.wc = new wc_mstDao().ViewDetail(item.BOMOperation.FirstOrDefault(x => x.oper_num == 10).wc).Uf_ClampingForce;
            ViewBag.wcP = previous?.BOM != null ? new wc_mstDao().ViewDetail(previous.BOMOperation.FirstOrDefault(x => x.oper_num == 10).wc).Uf_ClampingForce : null;
            ViewBag.BOMApp = BOM;
            ViewBag.IsApprove = isApprove;
            //số lần gia hạn
            ViewBag.CountExtend = new BOMApproveDao().CountExtend(BOM.BOMID,BOM.Suffix);
            return View(item);
        }
        [HttpPost]
        public ActionResult EditRequestExtension(long ID, DateTime Expiry, string reason)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var temp = new BOMApproveDao().ViewByID(ID);
            if (temp.EndDate < Expiry && temp.RDApprove == null && temp.CreateBy == session.UserName)
            {
                temp.CreateDate = DateTime.Now;
                temp.EndDate = Expiry;
                temp.BODApproveNote = reason;
                new BOMApproveDao().UpdateExpixy(temp);
            }
            return RedirectToAction("ListRequest", "BOMItem");
        }
        //[HttpPost]
        //public ActionResult ConfirmExtension(long ID, int type, string note, DateTime Expiry)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    if (new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName))
        //    {
        //        var item = new BOMApproveDao().ViewByID(ID);
        //        item.EndDate = Expiry;
        //        item.RDAppoveNote = note;
        //        item.RDApprove = type;
        //        new BOMApproveDao().RDApproveExpiry(item);
        //    }
        //    return RedirectToAction("ListRequest", "BOMItem");
        //}
        [HttpPost]
        public ActionResult ApproveRD(long ID, int type, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new BOMApproveDao().ViewByID(ID);
            if (new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName))
            {
                var model = new BOMApproveDao().RDApprove(session.UserName, type, ID, note);
                if (model)
                {
                    TempData["Message"] = "1:Duyệt thành công";
                }
                else
                {
                    TempData["Message"] = "0:Chưa ghi lý do từ chối / BOD đã duyệt / BOD đã từ chối";
                }
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Json(new { status = true });
        }
        [HttpPost]
        public ActionResult ApproveBOD(long ID, int type, string note, DateTime startDate, DateTime endDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new BOMApproveDao().ViewByID(ID);
            if (new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName))
            {
                var model = new BOMApproveDao().BODApprove(ID, session.UserName, type, note, startDate, endDate);
                if (model)
                {
                    TempData["Message"] = "1:Duyệt thành công";
                    new job_mstDao().ApproveBOM(item.BOMID, item.Suffix);
                    new job_sch_mstDao().ChangeEndDateVersion(item.BOMID, item.Suffix, startDate, endDate);

                }
                else
                {
                    TempData["Message"] = "0:Chưa ghi lý do từ chối";
                    new job_mstDao().RefuseBOM(item.BOMID, item.Suffix);
                }
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Json(new { status = true });
        }
        public ActionResult CheckViewBOM(string BOM, int suffix)
        {
            return ViewBOM(BOM, suffix);
        }
        //Kiểm tra loại BOM by ID => View
        public ActionResult CheckBOMDetail(string BOM, int suffix)
        {
            if (BOM.Contains("82-"))
            {
                return BOMDetailEN(BOM, suffix);
            }
            else if (BOM.Contains("83-"))
            {
                return BOMDetailXI(BOM, suffix);
            }
            else if (BOM.Contains("84-"))
            {
                return BOMDetailSN(BOM, suffix);
            }
            else if (BOM.Contains("85-"))
            {
                return BOMDetailLR(BOM, suffix);
            }
            else if (BOM.Contains("86-"))
            {
                return BOMDetailIN(BOM, suffix);
            }
            else if (BOM.Contains("87-"))
            {
                return BOMDetailTHOI(BOM, suffix);
            }
            else
            {
                return BOMDetail(BOM, suffix);
            }
        }

        public ActionResult BOMDetailEN(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetailXI(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetailSN(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetailLR(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetailIN(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetailTHOI(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult BOMDetail(string BOM, int suffix)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.ApproveBOM = new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) || new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName);
            return View(item);
        }
        public ActionResult VersionBOM(string searchString, string status, int page = 1, int pagesize = 15)
        {
            var eItemDao = new eItemDao();
            var jschDao = new job_sch_mstDao();
            var collection = new job_mstDao().ListVersion(searchString, status, page, pagesize);

            foreach (var item in collection)
            {
                var temp = jschDao.ViewDetail(item.job, item.suffix);
                //var itemapp = new job_mstApprove { item = item.item, job = item.job, suffix = item.suffix, Uf_Creator = item.Uf_Creator, Uf_Note = item.Uf_Note, Uf_BOMPhase = item.Uf_BOMPhase, Uf_ApprovalStat = item.Uf_ApprovalStat };
                item.ItemName = eItemDao.GetName(item.item);
                item.StartDate = temp.start_date;
                item.EndDate = temp.end_date;
            }

            ViewBag.Status = status;
            ViewBag.searchString = searchString;
            return View(collection);
        }
        public ActionResult ViewBOM(string BOM, int suffix)
        {
            var item = new FullBOMApprove().GetDetail(BOM, suffix);
            var itemBom = new eItemDao().ViewDetail1(item.BOM.item);
            ViewBag.Time = new job_sch_mstDao().ViewDetail(BOM, suffix);
            ViewBag.Item = itemBom;
            ViewBag.NameMold = new eItemDao().ViewDetail1(itemBom.item).item;
            ViewBag.ItemSys = new eItemDao().ViewDetail(item.BOM.item);
            ViewBag.wc = new wc_mstDao().ViewDetail(item.BOMOperation.FirstOrDefault(x => x.oper_num == 10).wc).Uf_ClampingForce;
            return View(item);
        }
        //Xóa duyệt BOM
        [HttpPost]
        public ActionResult Cancel(long id) 
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new BOMApproveDao().ViewByID(id);
            if(model.CreateBy == session.UserName)
            {
                var item = new BOMApproveDao().Cancel(id);
                if (item)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Đã duyệt không được xóa";
                }
                
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return RedirectToAction("ListRequest");
            
        }
        //[HttpPost]
        //public ActionResult BODApproveBOM(string BOM, int suffix, int type, string note)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var CheckApprove = new BOMApproveDao().ViewDetailNew(BOM, suffix);
        //    if (new PermissionDao().CheckPermissionPRO("ApproveBOMBOD", session.UserName) && CheckApprove.RDApprove == 1)
        //    {
        //        var item = new BOMApprove { BOMID = BOM, Suffix = suffix, BODApprove = type, BODApproveNote = note };
        //        new BOMApproveDao().BODApprove(item);
        //        if (CheckApprove.BODApprove != type)
        //        {
        //            if (type == 1)
        //            {
        //                //Duyệt BOM
        //                new job_mstDao().ApproveBOM(BOM, suffix);
        //                //Điều chỉnh ngày version cũ
        //                if (suffix > 0)
        //                {
        //                    new job_sch_mstDao().ChangeEndDateVersion(BOM, suffix, CheckApprove.StartDate.Value, CheckApprove.EndDate.Value);
        //                }
        //                //Copy BOM to System
        //                //var ItemBOM = new job_mstDao().ViewDetail(BOM, suffix);
        //                //var ListOpe = new jobroute_mstDao().ListByBOM(BOM, suffix);
        //                //var ListMat = new jobmatl_mstDao().ListByBOM(BOM, suffix);
        //                //foreach (var BomOpe in ListOpe)
        //                //{
        //                //    var itemOpe = new BOMItem
        //                //    {
        //                //        IDItem = ItemBOM.item,
        //                //        Suffix = ItemBOM.suffix,
        //                //        IDBOMERP = ItemBOM.job,
        //                //        IDMachine = BomOpe.wc,
        //                //        TypeName = ItemBOM.Uf_BOMPhase,
        //                //        MachineHour = new jrt_sch_mstDao().GetMach(BOM, suffix, BomOpe.oper_num),
        //                //        LabourHour = new jrt_sch_mstDao().GetLab(BOM, suffix, BomOpe.oper_num),
        //                //        Note = ItemBOM.Uf_Note,
        //                //        Oper = BomOpe.oper_num.ToString(),
        //                //        Yield = 0
        //                //    };
        //                //    var IDBOM = new BOMItemDao().Insert(itemOpe, session.UserName);
        //                //    foreach (var BOMMat in ListMat.Where(x => x.oper_num == BomOpe.oper_num))
        //                //    {
        //                //        var itemMat = new BOMItemDetail
        //                //        {
        //                //            ID = IDBOM,
        //                //            ItemID = BOMMat.item,
        //                //            Quatity = Decimal.ToDouble(BOMMat.matl_cost_conv.Value),
        //                //            Type = BOMMat.units,
        //                //            MaterialName = BOMMat.description,
        //                //            Unit = BOMMat.u_m,
        //                //            Oper = BomOpe.oper_num.ToString(),
        //                //            ScrapFactor = Decimal.ToDouble(BOMMat.scrap_fact.Value),
        //                //            ModifyDate = DateTime.Now,
        //                //            ModifyBy = session.UserName,
        //                //        };
        //                //        new BOMItemDetailDao().Insert(itemMat);
        //                //    }
        //                //}
        //            }
        //            else
        //            {
        //                //Từ chối BOM
        //                new job_mstDao().RejectedBOM(BOM, suffix);
        //            }
        //        }
        //    }
        //    return RedirectToAction("ListBOMApprove", "BOMItem");
        //}
        //[HttpPost]
        //public ActionResult RDApprovedBOM(string BOM, int suffix, int type, DateTime? startDate, DateTime? endDate, string note)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    if (new PermissionDao().CheckPermissionPRO("ApproveBOMRD", session.UserName))
        //    {
        //        var temp = new job_sch_mstDao().ViewDetail(BOM, suffix);
        //        if (startDate == null)
        //        {
        //            startDate = temp.start_date;
        //        }
        //        if (endDate == null)
        //        {
        //            endDate = temp.end_date;
        //        }
        //        var item = new BOMApprove { BOMID = BOM, Suffix = suffix, StartDate = startDate, EndDate = endDate, RDAppoveNote = note, RDApprove = type };
        //        new BOMApproveDao().RDApprove(item);
        //        if (type == 0)
        //        {
        //            item.BODApprove = 0;
        //            item.BODApproveNote = "Auto: RD Reject";
        //            new BOMApproveDao().BODApprove(item);
        //            new job_mstDao().RejectedBOM(BOM, suffix);
        //        }
        //    }
        //    return RedirectToAction("ListBOMApprove", "BOMItem");
        //}
        //Danh sách BOM cần Approve từ ERP
        //public ActionResult ListBOMApprove(string searchString, string type, string status, int page = 1, int pagesize = 30)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var model = new List<job_mstApprove> { };
        //    var BOMAppDao = new BOMApproveDao();
        //    var eItemDao = new eItemDao();
        //    foreach (var item in new job_mstDao().ListApprovePedding("P"))
        //    {
        //        var BOMApprove = BOMAppDao.ViewDetailNew(item.job, item.suffix);
        //        var itemapp = new job_mstApprove { item = item.item, job = item.job, suffix = item.suffix, Uf_Creator = item.Uf_Creator, Uf_Note = item.Uf_Note, Uf_BOMPhase = item.Uf_BOMPhase };
        //        itemapp.ItemName = eItemDao.GetName(item.item);
        //        if (BOMApprove != null)
        //        {
        //            itemapp.BODApprove = BOMApprove.BODApprove;
        //            itemapp.BODApproveDate = BOMApprove.BODApproveDate;
        //            itemapp.RDApprove = BOMApprove.RDApprove;
        //            itemapp.RDApproveDate = BOMApprove.RDApproveDate;
        //        }
        //        else
        //        {
        //            var itemBOMApprove = new BOMApprove { BOMID = item.job, Suffix = item.suffix, Type = 1, CreateBy = session.UserName, CreateDate = DateTime.Now };
        //            BOMAppDao.Insert(itemBOMApprove);
        //        }
        //        model.Add(itemapp);
        //    }
        //    if (!string.IsNullOrEmpty(type))
        //    {
        //        if (type == "N")
        //        {
        //            model = model.Where(x => x.suffix == 0).ToList();
        //        }
        //        else
        //        {
        //            model = model.Where(x => x.suffix != 0).ToList();
        //        }
        //    }
        //    if (!string.IsNullOrEmpty(status))
        //    {
        //        if (status == "A")
        //        {
        //            model = model.Where(x => x.RDApprove == 1).ToList();
        //        }
        //        else
        //        {
        //            model = model.Where(x => x.RDApprove != 1).ToList();
        //        }
        //    }
        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.item.Contains(searchString) || x.job.Contains(searchString) || x.ItemName.Contains(searchString)).ToList();
        //    }
        //    ViewBag.searchString = searchString;
        //    ViewBag.Type = type;
        //    ViewBag.Status = status;
        //    return View(model.ToPagedList(page, pagesize));
        //}
        //public ActionResult ApproveBOM(long ID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check0 = new PermissionDao().CheckPermissionPRO("ViewBOMProduct", session.UserName);
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check0 == false && check1 == false)
        //    { return RedirectToAction("Index", "BOMItem"); }
        //    else
        //    {
        //        var dao3 = new FullBOM();
        //        FullBOM item = dao3.GetDetail(ID);
        //        SetViewBag2(item.item.IDMachine);
        //        ViewBag.loginUser = session.UserName;
        //        ViewBag.permissionEdited = check1;
        //        return View(item);
        //    }
        //}

        //public void SetViewBag()
        //{
        //    var dao = new ItemDao();
        //    ViewBag.listProduct = dao.ListNameProduct();
        //}
        //public void SetViewBag2(string workID)
        //{
        //    var dao = new WorkCenterDao();
        //    ViewBag.WorkCenter = dao.ListAll();
        //    ViewBag.Operation = new StepProductionDao().ListAll();
        //}
        //public ActionResult Index(string searchString,string type, int page = 1, int pageSize = 40)
        //{
        //    var dao = new BOMItemDao();
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    ViewBag.userName = session.UserName;
        //    IEnumerable<BOMIndex> model = null;
        //    model = dao.ListAllPaging(searchString,type, page, pageSize);
        //    ViewBag.SearchString = searchString;
        //    ViewBag.Type = type;
        //    return View(model);
        //}
        //public ActionResult IndexE(string searchString,string type, int page = 1, int pageSize = 40)
        //{
        //    var dao = new BOMItemDao();
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    ViewBag.userName = session.UserName;
        //    IEnumerable<BOMIndex> model = null;
        //    model = dao.ListAllPagingE(searchString,type, page, pageSize);
        //    ViewBag.SearchString = searchString;
        //    ViewBag.Type = type;
        //    return View(model);
        //}
        //[HttpPost]
        //public ActionResult Approved(long idbomD)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check = new PermissionDao().CheckPermissionPRO("ApprovalBOM", session.UserName);
        //    if (check)
        //    {
        //        var kq = new BOMItemDao().Approved(idbomD, session.UserName);
        //        if(kq)
        //        { TempData["Message"] = "1:Lưu thành công"; }
        //        else { TempData["Message"] = "0:Lưu thất bại"; }
        //    }
        //    else
        //    {
        //        TempData["Message"] = "2:Lưu thất bại, Bạn chưa được phân quyền";
        //    }    
        //    return RedirectToAction("IndexE", "BOMItem");
        //}

        //[HttpGet]
        //public ActionResult Create(string ID)
        //{
        //     var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check1 == true)
        //    {
        //    var full = new FullBOM();
        //    var itemm = new BOMItem();
        //    SetViewBag2("XI11");
        //    SetViewBag();
        //    itemm.IDItem = ID;
        //    full.item = itemm;
        //    return View(full);
        //    }
        //    else { return RedirectToAction("IndexE", "BOMItem"); }
        //}
        //public ActionResult CreateE(string ID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check1 == true)
        //    {
        //        var full = new FullBOM();
        //        var itemm = new BOMItem();

        //        SetViewBag2("XI11");
        //        SetViewBag();
        //        itemm.IDItem = ID;
        //        full.item = itemm;
        //        return View(full);
        //    }
        //    else { return RedirectToAction("IndexE", "BOMItem"); }
        //}
        //[HttpGet]
        //public ActionResult Copy(long ID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check1 == true)
        //    {
        //        var dao3 = new FullBOM();
        //        SetViewBag2("XI11");
        //        SetViewBag();
        //        FullBOM item = dao3.GetDetail(ID);
        //        SetViewBag2(item.item.IDMachine);
        //        return View(item);
        //    }
        //    else { return RedirectToAction("Index", "BOMItem"); }
        //}
        //[HttpGet]
        //public ActionResult Edit(long ID)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check0 = new PermissionDao().CheckPermissionPRO("ViewBOMProduct", session.UserName);
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check0 == false && check1 == false)
        //    { return RedirectToAction("IndexE", "BOMItem"); }
        //    else
        //    {
        //        var dao3 = new FullBOM();
        //        FullBOM item = dao3.GetDetail(ID);
        //        SetViewBag();
        //        SetViewBag2(item.item.IDMachine);
        //        ViewBag.loginUser = session.UserName;
        //        ViewBag.permissionEdited = check1;
        //        return View(item);
        //    }
        //}
        //[HttpPost]
        //public ActionResult Create(FullBOM a)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check1 == true)
        //    {
        //        var dao1 = new BOMItemDao();
        //        var dao2 = new BOMItemDetailDao();

        //        double id;
        //        id = dao1.Insert(a.item, session.UserName);
        //        foreach (var d in a.detail)
        //        {

        //            if (d.ItemID != null && d.ItemID != "")
        //            {
        //                d.ID = a.item.ID;
        //                d.Oper = a.item.Oper;
        //                d.ModifyBy = session.UserName;
        //                d.ModifyDate = DateTime.Now;
        //                dao2.Insert(d);
        //            }
        //        }
        //        if (id > 0)
        //        {
        //            TempData["Message"] = "1:Lưu thành công";                   
        //        }
        //        else
        //        {
        //            TempData["Message"] = "0:Lưu thất bại";
        //        }
        //    }
        //    return RedirectToAction("IndexE", "BOMItem");
        //}
        //[HttpPost]
        //public ActionResult Edit(FullBOM a)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check1 = new PermissionDao().CheckPermissionPRO("EditBOMProduct", session.UserName);
        //    if (check1)
        //    {
        //        var dao1 = new BOMItemDao();
        //        var dao2 = new BOMItemDetailDao();
        //        BOMItem itemOld = new BOMItemDao().ViewDetail(a.item.ID);
        //        if(itemOld.Approved==false)
        //        {
        //            List<BOMItemDetail> detailOld = new BOMItemDetailDao().ListID(a.item.ID);
        //            bool owner = false;
        //            if (session.UserName == itemOld.ModifyBy)
        //            { owner = true; }
        //            if (owner)
        //            {
        //                dao1.Update(a.item, session.UserName);
        //            }

        //            /////////////// Xóa VT trong detail cu //////////////////
        //            foreach (var item in detailOld)
        //            {
        //                if (session.UserName == item.ModifyBy)
        //                {
        //                    new BOMItemDetailDao().Delete(item.ID, item.ItemID, item.Type);
        //                }
        //            }
        //            /////////////// Them VT trong detail moi//////////////////
        //            List<BOMItemDetail> detailcurrent = new BOMItemDetailDao().ListID(a.item.ID);
        //            foreach (var item in a.detail)
        //            {
        //                bool itemisold = false;
        //                foreach (var itemold in detailcurrent)
        //                {
        //                    if (item.ItemID == itemold.ItemID && item.Type == itemold.Type)
        //                    { itemisold = true; }

        //                }
        //                if (itemisold == false && item.ItemID != null && item.ItemID != "")
        //                {
        //                    item.ID = a.item.ID;
        //                    item.Oper = a.item.Oper;
        //                    item.ModifyBy = session.UserName;
        //                    item.ModifyDate = DateTime.Now;
        //                    dao2.Insert(item);
        //                }
        //            }
        //            TempData["Message"] = "1:Lưu thành công";
        //        }
        //        else
        //        {
        //            TempData["Message"] = "2:Lưu thất bại, Đã được duyệt không được chỉnh sửa, cần bỏ duyệt trước khi chỉnh sửa";
        //        }               
        //    }
        //    else
        //    {
        //        TempData["Message"] = "2:Lưu thất bại, Bạn chưa được phân quyền";
        //    }    

        //    return RedirectToAction("IndexE", "BOMItem");
        //}


    }
}
