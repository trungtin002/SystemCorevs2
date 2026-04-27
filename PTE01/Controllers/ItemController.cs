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
using System.IO;
using System.Web.Script.Serialization;
using System.Data.OleDb;
using System.Data;

namespace PTE01.Controllers
{
    public class ItemController : BaseController
    {

        //public void LoadCombo()
        //{
        //    var dao1 = new ProductCodeDao();
        //    var dao2 = new UnitofMeasureDao();
        //    var dao3 = new ItemGroupDao();
        //    var dao4 = new ItemTypeDao();
        //    ViewBag.ProductCode = new SelectList(dao1.ListAll(), "ID", "Name");
        //    ViewBag.UM = new SelectList(dao2.ListAll(), "ID", "Name");
        //    ViewBag.Type2 = new SelectList(dao3.ListAll(), "ID", "Name");
        //    ViewBag.Type = new SelectList(dao4.ListAll(), "ID", "Name");
        //}
        //public void LoadCombo(string id1, string id2, string id3, string id4)
        //{
        //    var dao1 = new ProductCodeDao();
        //    var dao2 = new UnitofMeasureDao();
        //    var dao3 = new ItemGroupDao();
        //    var dao4 = new ItemTypeDao();
        //    ViewBag.ProductCode = new SelectList(dao1.ListAll(), "ID", "Name", id1);
        //    ViewBag.UM = new SelectList(dao2.ListAll(), "ID", "Name", id2);
        //    ViewBag.Type2 = new SelectList(dao3.ListAll(), "ID", "Name", id3);
        //    ViewBag.Type = new SelectList(dao4.ListAll(), "ID", "Name", id4);
        //}
        //public ActionResult Index(string searchString, int page = 1, int pageSize = 20)
        //{
        //    Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
        //    var dao = new ItemDao();
        //    IEnumerable<ItemIndex> model = null;
        //    model = dao.ViewListPage(searchString, page, pageSize);
        //    ViewBag.SearchString = searchString;
        //    return View(model);
        //}
        public ActionResult IndexDocOff(string searchString,string loaitk, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new ItemDao();
            IEnumerable<ItemIndexDoc> model = null;
            model = dao.ViewListPageDoc(searchString,loaitk, page, pageSize);
            foreach(var item in model)
            {
                item.SLDoc = new DocumentCoreOfficialDao().CountQtyDoc1(item.ItemId);
                //item.SLDocMD = new DocumentCoreOfficialItemDao().CountDoc(item.ItemId);
            }
            ViewBag.listgroup = new ItemGroupDao().ListAll();
            ViewBag.SearchString = searchString;
            ViewBag.loaitk = loaitk;
            return View(model);
        }
        //public ActionResult IndexQC(string searchString, int page = 1, int pageSize = 20)
        //{
        //    Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
        //    var dao = new ItemDao();
        //    IEnumerable<ItemIndex> model = null;
        //    model = dao.ViewListPage(searchString, page, pageSize);
        //    ViewBag.SearchString = searchString;
        //    return View(model);
        //}

        //public ActionResult ToolPrintCard(string id)
        //{
        //    return View();
        //}
        //public ActionResult PrintCard(ListString strArrayOne)
        //{
        //    ViewBag.logoCom = new InfoComDao().ViewDetail("Main").Logo1;
        //    var model = new List<Item>();
        //    foreach (var iditem in strArrayOne.chuoi)
        //    {
        //        var kh0 = new ItemDao().ViewDetail(iditem);
        //        model.Add(kh0);
        //    }
        //    ViewBag.totallist = model;

        //    return View();
        //}
        //[HttpGet]
        //public ActionResult Create()
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check0 = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);
        //    if (check0)
        //    {
        //        Session["FOLDERPATH_SESSION"] = "Item";
        //        LoadCombo();
        //        return View();
        //    }
        //    else
        //    {
        //        return Redirect(Session["CurrentLink"].ToString());
        //    }
        //}
        //[HttpPost]
        //public ActionResult Create(Item a)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //        var check0 = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);
        //        if (check0)
        //        {
        //            CreateAllItem(a, session.UserName);
        //        }

        //    }
        //    return Redirect(Session["CurrentLink"].ToString());
        //}
        //public void CopyImgPTEtoNIP(string pathimg)
        //{
        //    try
        //    {
        //        string des = pathimg.Replace("systempte", "systemniplas");
        //        System.IO.File.Copy(pathimg, des, true);
        //    }
        //    catch  { }
        //}
        //public string CreateAllItem(Item a, string createby)
        //{
        //    string thongbao = "...";
        //    string thongbao2 = "";
        //    var dao = new ItemDao();
        //    a.ModifyDate = DateTime.Now;
        //    a.CreateDate = DateTime.Now;
        //    a.CreateBy = createby;
        //    a.ModifyBy = createby;
        //    a.ProductCode = new ItemGroupDao().ViewDetail(a.Type2).ProductCode;
        //    try
        //    {
        //        if (!string.IsNullOrEmpty(a.Img))
        //        {
        //            new BaseTool().ResizeImg(Server.MapPath(a.Img), 400);
        //        }
        //    }
        //    catch { thongbao2 = ",resizeimg eror"; }
        //    string iditem = dao.Insert2(a);
        //    if (iditem != "newnotok")
        //    {
        //        thongbao = iditem + "#created";
        //        #region create item FAST
        //        bool UpdatedFast = new ConfigDao().GetStatus("UpdateVTFastKho");
        //        if (UpdatedFast)
        //        {
        //            try
        //            {
        //                var itemF = new Model.EFFASTKHO.dmvt();
        //                itemF.nh_vt3 = a.Type2;
        //                itemF.ma_vt = a.ID;
        //                itemF.ten_vt = a.Name;
        //                itemF.dvt = a.UM;
        //                if (a.UM == "CAI")
        //                { itemF.dvt = "Cái"; }
        //                if (a.UM == "BO")
        //                { itemF.dvt = "Bộ"; }
        //                itemF.search = new StringHelper().ConvertKODau(a.ID + " " + a.Name);
        //                itemF.tk_vt = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_vt;
        //                itemF.loai_vt = new ItemGroupDao().ViewDetail(a.Type2).Fast_loai_vt;
        //                itemF.tk_gv = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_gv;
        //                itemF.tk_dt = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_dt;
        //                itemF.tk_tl = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_tl;
        //                itemF.tk_spdd = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_spdd;
        //                itemF.tk_cl_vt = new ItemGroupDao().ViewDetail(a.Type2).Fast_tk_cl_vt;

        //                new Model.DaoFASTKHO.dmvtDao().Insert(itemF);
        //                new ItemDao().UpdateModifyF(a.ID);
        //                thongbao = thongbao + "Fast ok.";
        //            }
        //            catch { thongbao = thongbao + "Fast fail."; }
        //        }

        //        #endregion

        //        #region create item ERP
        //        bool UpdatedERP = new ConfigDao().GetStatus("UpdateItemERP");
        //        if (UpdatedERP)
        //        {
        //            try
        //            {
        //                bool kq1 = new APIERP().InsertItem(a);
        //                if (kq1 == false)
        //                { thongbao = thongbao + "Erp fail."; }
        //                else
        //                { thongbao = thongbao + "Erp ok."; }
        //            }
        //            catch
        //            { thongbao = thongbao + "Erp fail."; }
        //        }
        //        #endregion
        //        #region create item Niplas
        //        bool UpdatedNip = new ConfigDao().GetStatus("UpdateItemNiplas");
        //        if (UpdatedNip)
        //        {
        //            try
        //            {
        //                bool kq1 = new Model.NIP.ItemPDao().Insert(a);
        //                if (kq1 == false)
        //                { thongbao = thongbao + "Nip fail."; }
        //                else
        //                { thongbao = thongbao + "Nip ok."; }
        //            }
        //            catch
        //            { thongbao = thongbao + "Nip fail."; }
        //            CopyImgPTEtoNIP(a.Img);/// đã sửa ngày 7/11
        //        }
        //        #endregion

        //        thongbao = thongbao + thongbao2;
        //        dao.UpdateHistory(a.ID, DateTime.Today.ToString() + thongbao);

        //    }
        //    else { thongbao = "create fail"; }

        //    return thongbao;
        //}
        //public string UpdateAllItem(Item a, string createby)
        //{
        //    string thongbao = "";
        //    a.ModifyBy = createby;
        //    a.ModifyDate = DateTime.Now;
        //    string search = new StringHelper().ConvertKODau(a.ID + " " + a.Name);
        //    bool kq = new ItemDao().Update(a);
        //    if (kq == true)
        //    {
        //        #region update Item Fast
        //        bool UpdatedFast = new ConfigDao().GetStatus("UpdateVTFastKho");
        //        if (UpdatedFast)
        //        {
        //            try
        //            {
        //                string Fdvt = a.UM;
        //                if (a.UM == "CAI")
        //                { Fdvt = "Cái"; }
        //                if (a.UM == "BO")
        //                { Fdvt = "Bộ"; }
        //                new Model.DaoFASTKHO.dmvtDao().Update(a.ID, a.Name, Fdvt, a.Type2, search, a.Status);
        //                new ItemDao().UpdateModifyF(a.ID);
        //            }
        //            catch { }
        //        }
        //        #endregion
        //        #region update Item ERP
        //        bool UpdatedERP = new ConfigDao().GetStatus("UpdateItemERP");
        //        if (UpdatedERP)
        //        {
        //            try
        //            {
        //                bool kq1 = new APIERP().UpdateItem(a);
        //                //new APIERP().CallStoredProcedureUpdateStatusITEM(a.ID, a.Status);
        //                if (kq1 == false)
        //                { thongbao = thongbao + "Erp up fail."; }
        //                else
        //                { thongbao = thongbao + "Erp up ok."; }
        //            }
        //            catch
        //            {
        //                thongbao = thongbao + "Erp up fail.";
        //            }
        //        }
        //        #endregion
        //        bool UpdatedNip = new ConfigDao().GetStatus("UpdateItemNiplas");
        //        if (UpdatedNip)
        //        {
        //            try
        //            {
        //                bool kq1 = new Model.NIP.ItemPDao().Update(a);
        //                if (kq1 == false)
        //                { thongbao = thongbao + "Nip up fail."; }
        //                else
        //                { thongbao = thongbao + "Nip up ok."; }
        //            }
        //            catch
        //            { thongbao = thongbao + "Nip up fail."; }
        //            CopyImgPTEtoNIP(a.Img);
        //            new ItemDao().UpdateHistory(a.ID, DateTime.Today.ToString() + thongbao);
        //        }
        //    }
        //    return thongbao;
        //}
        //[HttpGet]
        //public ActionResult Edit(string id)
        //{
        //    Session["FOLDERPATH_SESSION"] = "Item";
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var temp = new ItemDao().ViewDetail(id);
        //    LoadCombo(temp.ProductCode, temp.UM, temp.Type2, temp.Type);

        //    return View(temp);
        //}
        //[HttpGet]
        //public ActionResult EditQC(string id)
        //{
        //    Session["FOLDERPATH_SESSION"] = "ItemQC";
        //    //var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var temp = new ItemDao().ViewDetail(id);
        //    return View(temp);
        //}
        //[HttpPost]
        //public ActionResult EditQC(Item work)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //        var check0 = new PermissionDao().CheckPermissionPRO("ManageItemInfoQC", session.UserName);
        //        if (check0 == true)
        //        {
        //            var kq = new ItemDao().UpdateInfoQC(work);
        //            if (kq)
        //            {
        //                TempData["Message"] = "1:Lưu thông tin thành công";
        //            }
        //            else
        //            {
        //                TempData["Message"] = "0:Lưu thông tin thất bại";
        //            }

        //        }
        //    }
        //    return Redirect(Session["CurrentLink"].ToString());
        //}
        //[HttpPost]
        //public ActionResult DisableItem(string maitem, string lydohuy)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check0 = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);
        //    if (check0 == true)
        //    {
        //        if (lydohuy.Length > 10)
        //        {
        //            new ItemDao().DisableItem(maitem, DateTime.Today + " " + session.UserName + " ngưng sử dụng " + lydohuy);

        //            /////////////////////////////////////////////////////
        //            bool UpdatedNip = new ConfigDao().GetStatus("UpdateItemNiplas");
        //            if (UpdatedNip)
        //            {
        //                try
        //                {
        //                    new Model.NIP.ItemPDao().DisableItem(maitem, DateTime.Today + " " + session.UserName + " ngưng sử dụng " + lydohuy);
        //                }
        //                catch
        //                { TempData["Message"] = "0:Update to NIPLAS bị lỗi"; }                       
        //            }

        //           ///////////////////////////////////////////////////////////////
        //            try
        //            {
        //                new APIERP().CallStoredProcedureUpdateStatusITEM(maitem, false);                       
        //            }
        //            catch
        //            {
        //                TempData["Message"] = "0:Update to ERP bị lỗi";
        //            }
        //            TempData["Message"] = "1:Lưu thông tin thành công";
        //        }
        //        else
        //        {
        //            TempData["Message"] = "0:Lý do ngưng sử dụng phải nhiều hơn 10 ký tự";
        //        }
        //    }
        //    else
        //    {
        //        TempData["Message"] = "0:Bạn không được phân quyền";
        //    }

        //    return Redirect(Session["CurrentLink"].ToString());
        //}
        //[HttpPost]
        //public ActionResult EnableItem(string maitem, string lydohuy)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check0 = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);
        //    if (check0 == true)
        //    {
        //        if (lydohuy.Length > 10)
        //        {
        //            new ItemDao().EnableItem(maitem, DateTime.Today + " " + session.UserName + " kích hoạt sử dụng " + lydohuy);

        //            /////////////////////////////////////////////////////
        //            bool UpdatedNip = new ConfigDao().GetStatus("UpdateItemNiplas");
        //            if (UpdatedNip)
        //            {
        //                try
        //                {
        //                    new Model.NIP.ItemPDao().EnableItem(maitem, DateTime.Today + " " + session.UserName + " kích hoạt sử dụng " + lydohuy);
        //                }
        //                catch
        //                { TempData["Message"] = "0:Update to NIPLAS bị lỗi"; }
        //            }

        //            ///////////////////////////////////////////////////////////////
        //            try
        //            {
        //                new APIERP().CallStoredProcedureUpdateStatusITEM(maitem, true);
        //            }
        //            catch
        //            {
        //                TempData["Message"] = "0:Update to ERP bị lỗi";
        //            }
        //            TempData["Message"] = "1:Lưu thông tin thành công";
        //        }
        //        else
        //        {
        //            TempData["Message"] = "0:Lý do kích hoạt sử dụng phải nhiều hơn 10 ký tự";
        //        }
        //    }
        //    else
        //    {
        //        TempData["Message"] = "0:Bạn không được phân quyền";
        //    }

        //    return Redirect(Session["CurrentLink"].ToString());
        //}
        //[HttpPost]
        //public ActionResult Edit(Item work)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //        var check0 = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);

        //        if (check0 == true)
        //        {
        //            UpdateAllItem(work, session.UserName);

        //        }
        //    }
        //    return Redirect(Session["CurrentLink"].ToString());
        //}
        //public JsonResult FindNameVT(string name)
        //{
        //    List<Model.View.Dropdownlist6> model = new ItemDao().FindName(name).ToList();
        //    return Json(new
        //    {
        //        status = new JavaScriptSerializer().Serialize(model)
        //    });

        //}
        //public JsonResult FindFullNameVT(string name)
        //{
        //    List<Model.View.Dropdownlist2> model = new ItemDao().FindFullName(name).ToList();
        //    return Json(new
        //    {
        //        status = new JavaScriptSerializer().Serialize(model)
        //    });

        //}
        //public JsonResult FindNameVTMultiUM(string name)
        //{
        //    List<Model.View.Dropdownlist6> model = new ItemDao().FindName(name).ToList();
        //    var dao = new ItemPackingDao();
        //    if (model != null)
        //    {
        //        foreach (var item in model)
        //        {
        //            item.UnitId = item.UnitId + "," + dao.GetListStringUMConvert(item.ItemId);
        //        }
        //    }
        //    return Json(new
        //    {
        //        status = new JavaScriptSerializer().Serialize(model)
        //    });

        //}
        //[HttpPost]
        //public ActionResult Upload(string baseData)
        //{
        //    if (HttpContext.Request.Files.AllKeys.Any())
        //    {
        //        for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
        //        {
        //            var file = HttpContext.Request.Files["files" + i];
        //            if (file != null)
        //            {
        //                var fileSavePath = Path.Combine(Server.MapPath("/App_Data/uploads/"), file.FileName);
        //                file.SaveAs(fileSavePath);
        //            }
        //        }
        //    }
        //    return View();
        //}
        //public ActionResult LoadDtExcel()
        //{
        //    return View();
        //}
        //public FileResult DownloadTemplate()
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    if (session != null)
        //    {
        //        string filename = "template-import-item.xlsx";
        //        string mapfile = Server.MapPath("/App_Data/template/");
        //        byte[] fileBytes = System.IO.File.ReadAllBytes(mapfile + filename);
        //        return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        //    }
        //    else { return null; }
        //}
        //[HttpPost]
        //public ActionResult UploadFormat(string baseData)
        //{
        //    if (HttpContext.Request.Files.AllKeys.Any())
        //    {
        //        for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
        //        {
        //            var file = HttpContext.Request.Files["files" + i];
        //            if (file != null)
        //            {
        //                var fileSavePath = Path.Combine(Server.MapPath("/App_Data/uploads/"), file.FileName);
        //                file.SaveAs(fileSavePath);
        //            }
        //        }
        //    }
        //    return View();
        //}
        //public ActionResult LoadDataFromExcelToGV(string linkfile)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var check = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);
        //    if (check)
        //    {
        //        string filep = Server.MapPath(linkfile);
        //        //LoadDataFromExcelToGV(filep, "xlsx", "yes");
        //        if (linkfile != null && linkfile.Length > 3)
        //        {
        //            string con = System.Configuration.ConfigurationManager.ConnectionStrings["excelcon"].ConnectionString;
        //            con = String.Format(con, filep, "yes");
        //            System.Data.OleDb.OleDbConnection excelcon = new OleDbConnection(con);
        //            excelcon.Open();
        //            DataTable exceldta = excelcon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        //            string excelsheetname = exceldta.Rows[0]["TABLE_NAME"].ToString();
        //            OleDbCommand selectcommand = new OleDbCommand("Select * from[" + excelsheetname + "]", excelcon);
        //            OleDbDataAdapter da = new OleDbDataAdapter(selectcommand);
        //            DataTable dt = new DataTable();
        //            da.Fill(dt);
        //            excelcon.Close();
        //            ViewBag.daTable = dt;
        //        }

        //        return View();
        //    }
        //    else
        //    {
        //        return RedirectToAction("Index", "Home");
        //    }
        //}

        //[HttpPost]
        //public JsonResult ImportItemDetail(string subject)
        //{
        //    string result = "new temp";
        //    try
        //    {
        //        int so00 = subject.IndexOf("#$00") + 5;
        //        int so01 = subject.IndexOf("#$01") + 5;
        //        int so02 = subject.IndexOf("#$02") + 5;
        //        int so03 = subject.IndexOf("#$03") + 5;
        //        int so04 = subject.IndexOf("#$04") + 5;
        //        int so05 = subject.IndexOf("#$05") + 5;
        //        int so06 = subject.IndexOf("#$06") + 4;
        //        int socuoi = subject.IndexOf("#$end");
        //        string itemcode = subject.Substring(so00, so01 - so00 - 5).Trim();
        //        string itemname = subject.Substring(so01, so02 - so01 - 5).Trim();
        //        string unit = subject.Substring(so02, so03 - so02 - 5).Trim();
        //        string itemtype = subject.Substring(so03, so04 - so03 - 5).Trim();
        //        string itemgroup = subject.Substring(so04, so04 - so03 - 5).Trim();
        //        string productcode = subject.Substring(so05, so05 - so04 - 5).Trim();
        //        string note = subject.Substring(so06, socuoi - so06).Trim();
        //        var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //        var check = new PermissionDao().CheckPermissionPRO("ManageItem", session.UserName);

        //        if (check == true && itemcode.Length > 3 && itemcode.Length < 17 && itemname.Length < 41)
        //        {
        //            Item a = new Item();
        //            a.ID = itemcode;
        //            a.Name = itemname;
        //            a.UM = unit;
        //            a.Type = itemtype;
        //            a.Type2 = itemgroup;
        //            a.ProductCode = productcode;
        //            a.Note = note;
        //            a.ModifyDate = DateTime.Now;
        //            a.CreateDate = DateTime.Now;
        //            a.CreateBy = session.UserName;
        //            a.ModifyBy = session.UserName;

        //            result = CreateAllItem(a, session.UserName);


        //        }
        //        else
        //        {
        //            result = "ERROR Permission";
        //        }
        //    }
        //    catch { result = "ERROR"; }

        //    return Json(new
        //    {
        //        status = result
        //    });

        //}
        //public JsonResult GetnewID(string igroup)
        //{
        //    string result = "no rule";
        //    try
        //    {

        //        var key = new ItemGroupDao().ViewDetail(igroup).RuleCode;
        //        string lastid = new ItemDao().GetLastIDByType(key);
        //        result = new TamCode().CreateNewID(lastid, key);

        //    }
        //    catch { result = "no rule"; }

        //    return Json(new
        //    {
        //        newid = result
        //    });

        //}

    }
}
