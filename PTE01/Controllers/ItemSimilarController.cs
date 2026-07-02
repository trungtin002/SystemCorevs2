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
            ViewBag.listItem2 = new List<Dropdownlist2>(); // Tránh tải hàng ngàn sản phẩm ban đầu để tăng tốc độ load trang
            return View();
        }
        public ActionResult Create(ItemSimilar a)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            a.ModifyBy = session.UserName;
            a.ModifyDate = DateTime.Now;
            string kq = new ItemSimilarDao().Insert(a);
            TempData["Message"] = kq;

            return RedirectToAction("ListRequestApprove");
        }

        [HttpPost]
        public JsonResult CheckItem1IsChild(string itemID1)
        {
            // Gọi tầng DAO để tìm tất cả các mã gốc cha của mã được chọn
            string parentRoots = new ItemSimilarDao().GetParentRoots(itemID1);
            bool isChild = !string.IsNullOrEmpty(parentRoots);
            return Json(new { isChild = isChild, parentRoot = parentRoots });
        }

        [HttpGet]
        public JsonResult SearchItems(string searchTerm, int page = 1, int pageSize = 20)
        {
            int totalCount;
            // Gọi tầng DAO thực hiện tìm kiếm, phân trang và AsNoTracking tối ưu hóa bộ nhớ
            var items = new ItemSimilarDao().SearchItems(searchTerm, page, pageSize, out totalCount);

            var results = items.Select(x => new
            {
                id = x.ID,
                text = x.Name
            }).ToList();

            bool more = (page * pageSize) < totalCount;

            return Json(new
            {
                results = results,
                pagination = new { more = more }
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            var model = new ItemSimilarDao().ViewDetail(id);
            var item2Ids = (model.ItemID2 ?? "")
                .Replace(" ", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            ViewBag.item2 = item2Ids;
            ViewBag.listItem = new DocumentCoreDao().ListNameProduct1();
            // Chỉ lấy các item đã liên kết ban đầu từ DB để hiển thị mặc định, tránh quá tải bộ nhớ
            ViewBag.listItem2 = new ItemSimilarDao().GetItemsByIDs(item2Ids);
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
        public ActionResult CancelItem(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);

            if (check)
            {
                bool ketqua = new ItemSimilarDao().Cancel(id);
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
        public JsonResult ApproveItemSimilar(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                new ItemSimilarDao().Approve(id, session.UserName);
                TempData["Message"] = "1: Thao tác thành công!";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập chức năng này";
            }

            return Json(new { success = true });
        }
        [HttpPost]
        public JsonResult RejectItemSimilar(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                new ItemSimilarDao().Reject(id, session.UserName);
                TempData["Message"] = "1: Đã từ chối yêu cầu!";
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

        [HttpGet]
        public ActionResult MyRequests(string searching, int page = 1, int pageSize = 20)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ItemSimilarDao().ListMyRequests(session.UserName, searching, page, pageSize);
            ViewBag.SearchString = searching;
            return View(model);
        }
    }
}
