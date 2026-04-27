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



namespace PTE01.Controllers
{
    public class ItemSimilarController : BaseController
    {

        public ActionResult Index(string searchString, string loais, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ItemSimilarDao().ViewListPage(searchString, loais, page, pageSize);
            ViewBag.SearchString = searchString;
            ViewBag.loais = loais;
            return View(model);
        }
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.listItem = new DocumentCoreDao().ListNameProduct1();
            ViewBag.listItem2 = new DocumentCoreDao().ListNameProduct();
            return View();
        }
        public ActionResult Create(ItemSimilar a)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            a.ModifyBy = session.UserName;
            a.ModifyDate = DateTime.Now;
            bool kq = new ItemSimilarDao().Insert(a);
            if (kq)
            { TempData["Message"] = "1:Lưu thành công"; }
            else { TempData["Message"] = "0:Lưu thất bại"; }

            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult Edit(string item1, string item2, string type)
        {
            var model = new ItemSimilarDao().ViewDetail(item1, item2, type);
            ViewBag.item2 = (model.ItemID2 ?? "")
            .Replace(" ", "")
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .ToList();
            ViewBag.listItem = new DocumentCoreDao().ListNameProduct1();
            ViewBag.listItem2 = new DocumentCoreDao().ListNameProduct();
            return View(model);
        }
        [HttpPost]
        public ActionResult Edit(ItemSimilar item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.ModifyBy = session.UserName;
            item.ModifyDate = DateTime.Now;
            var model = new ItemSimilarDao().Update(item);
            if (model)
            {
                TempData["Message"] = "1: Thao tác thành công!";
            }
            else
            {
                TempData["Message"] = "0: Đã được duyệt không thể chỉnh sửa!!";
            }
            return RedirectToAction("ListRequestApprove");
        }
        public ActionResult FolderItem(string itemId, string folder = null)
        {
            var model = new DocumentCoreDao().ItemDoc(itemId);
            if (folder != null)
            {
                ViewBag.folder = folder.Split(',').ToList();
            }
            var listGroup = new DocumentCoreGroupDao().ViewAllId(model);
            return PartialView("_FolderItem", listGroup);
        }
        [HttpPost]
        public ActionResult CancelItem(string id1, string id2, string types)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageItemSimilar", session.UserName);
            if (check)
            {
                bool ketqua = new ItemSimilarDao().Cancel(id1, id2, types);
                if (ketqua == false)
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập chức năng này";
            }
            return Json(new
            {
                status = true
            });

        }
        [HttpGet]
        public ActionResult ListItemNoneApprove(string searching, int page, int pageSize)
        {
            var model = new ItemSimilarDao().ListItemNoneApprove(searching, page, pageSize);
            return View(model);
        }
        [HttpPost]
        public JsonResult ApproveItemSimilar(string id1, string id2, string types)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                new ItemSimilarDao().Approve(id1, id2, types, session.UserName);
                TempData["Message"] = "1: Thao tác thành công!";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập chức năng này";
            }

            return Json(new { success = true });
        }
        [HttpGet]
        public ActionResult ListRequestApprove(string searching, int page = 1, int pageSize = 20)
        {
            var model = new ItemSimilarDao().ListAllPending(searching, page, pageSize);
            ViewBag.SearchString = searching;
            ViewBag.page = page;
            return View(model);
        }

    }
}
