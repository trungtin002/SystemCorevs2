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
using System.Web.Script.Serialization;

namespace PTE01.Controllers
{
    public class MaterialUsedController : BaseController
    {

        //[HttpPost]
        //public ActionResult AddListNew(ListMaterialUsed a)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    foreach(var item in a.detail)
        //    {
        //        try
        //        {
        //            item.CreateBy = session.UserName;
        //            item.Price = new DetailPTBDao().CheckLatestprice(item.ItemCode);
        //            new MaterialUsedDao().Insert(item);
        //        }
        //        catch { }               
        //    }
        //    return Redirect("~/"+a.linkpre);
        //}
        public ActionResult PartialViewAll(string typelink, string typeid, string typeid2)
        {
            ViewBag.typelink = typelink;
            ViewBag.typeid = typeid;
            ViewBag.typeid2 = typeid2;
            ViewBag.PartialViewAll = new MaterialUsedDao().ListDetail(typelink, typeid);
            return PartialView();
        }
        public ActionResult PartialViewAll2(string typelink, string typeid2)
        {
            ViewBag.typelink = typelink;
            ViewBag.typeid2 = typeid2;
            ViewBag.PartialViewAll = new MaterialUsedDao().ListDetail2(typelink, typeid2);
            return PartialView();
        }
        //public ActionResult EditItem(long id, int amount, string note)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var item = new CMMSItem { ID = id, Amount = amount, Note = note };
        //    var ID = new CMMSItemDao().Edit(item);
        //    return RedirectToAction("Index", "Project");
        //}

        //public JsonResult deleteItem(long ID)
        //{
        //    var item = new CMMSItemDao().Delete(ID);
        //    if (item == null)
        //    {
        //        return Json(new
        //        {
        //            status = new JavaScriptSerializer().Serialize(null)
        //        });
        //    }
        //    return Json(new
        //    {
        //        status = new JavaScriptSerializer().Serialize(item)
        //    });
        //}
        //public ActionResult ReportMaterialUsed1(string group, string start, string end)
        //{
        //    Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
        //    DateTime date1, date2;
        //    if (start != null)
        //    { date1 = Convert.ToDateTime(start); }
        //    else
        //    { date1 = DateTime.Today.AddHours(-18); }
        //    if (end != null)
        //    { date2 = Convert.ToDateTime(end); }
        //    else
        //    { date2 = DateTime.Now.AddHours(18); }
        //    List<UserAPI> listper = null;
        //    List<MaterialUsed> listmUsed = null;
        //    List<WarehouseDetail5> listmReceiver = null;
        //    List<Model.View.Dropdownlist2> listItem = null;
 
        //    listper =new UserDao().ListByListString(group);
        //    if (listper != null && listper.Count > 0)
        //    {

        //        // Danh sách vật tư đã xác nhận nhận 
        //        listmReceiver = new WarehouseDetailDao().GetListWithReceiver(listper.Select(x => x.Username).ToList(), date1, date2);
        //        // danh sách vật tư sử dụng
        //        listmUsed = new MaterialUsedDao().ListDetail(listper.Select(x => x.Username).ToList(), date1, date2);
        //        var temp1 = listmReceiver.Select(wd => new Model.View.Dropdownlist2(wd.MaterialCode, wd.MaterialName)).ToList();
        //        var temp2 = listmUsed.Select(wd => new Model.View.Dropdownlist2(wd.ItemCode, wd.ItemName)).ToList();
        //        try { listItem=temp1; } catch { }
        //        try { listItem.AddRange(temp2);} catch { }
        //        try { listItem = listItem.Distinct().ToList(); } catch { }
        //    }

        //    ViewBag.listItem = listItem;
        //    ViewBag.listmReceiver = listmReceiver;
        //    ViewBag.listmUsed = listmUsed;
        //    ViewBag.listper = listper;
        //    ViewBag.date1s = date1;
        //    ViewBag.date2s = date2;
        //    ViewBag.group = group;
        //    return View();
        //}

    }
}
