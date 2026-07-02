using Model.Code;
using Model.Dao;
using Model.EF;
using Model.View;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace PTE01.Controllers
{
    public class AssetController : Controller
    {
        private AssetsDao _dao = new AssetsDao();

        // GET: /Asset/
        public ActionResult Index(string searchString, string status, string position = null, string costcenter = null)
        {
            var model = _dao.ListAllFiltered(searchString, status, position, costcenter);
            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.Position = position;
            ViewBag.CostCenter = costcenter;

            var ownerIds = model.Where(x => !string.IsNullOrEmpty(x.Owner)).Select(x => x.Owner).Distinct().ToList();
            var personalDao = new PersonalDao();
            ViewBag.OwnerDetails = personalDao.GetOwnerDetails(ownerIds);

            // Tải danh sách bộ phận cho bộ lọc Cost Center (Lấy từ DAO)
            var personalGroupDao = new PersonalGroupDao();
            var depts = personalGroupDao.ListPersonalGroupsDropdown();
            ViewBag.Departments = new SelectList(depts, "ID", "Name", costcenter);

            // Ánh xạ tên bộ phận hiển thị trên danh sách
            var deptIds = model.Where(x => !string.IsNullOrEmpty(x.Department)).Select(x => x.Department).Distinct().ToList();
            ViewBag.DepartmentDetails = personalGroupDao.GetDeptNamesMapping(deptIds);

            return View(model);
        }

        // GET: /Asset/DashBoard
        public ActionResult DashBoard(string searchString, int? month, int? year) 
        {
            // Lấy thông tin thống kê tài sản cho Dashboard (Có lọc)
            var stats = _dao.GetDashboardStats(searchString, month, year);
            ViewBag.SearchString = searchString;
            ViewBag.SelectedMonth = month;
            ViewBag.SelectedYear = year;
            return View(stats);
        }

        [HttpGet]
        public ActionResult Create(string parentId = null)
        {
            SetViewBags(parentId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Asset asset, HttpPostedFileBase imageAsset)
        {
            
                try
                {
                    var id = _dao.Insert(asset, imageAsset);
                    if (!string.IsNullOrEmpty(id))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "Thêm tài sản thất bại");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            
            SetViewBags(asset.ParentAssetID, asset.GroupType, asset.Owner);
            return Redirect("Asset/ApproveIndex");
        }

        [HttpGet]
        public ActionResult Edit(string id) 
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.user = session.UserID;    
            var asset = _dao.GetById(id);
            if (asset == null)
            {
                return HttpNotFound();
            }
            SetViewBags(asset.ParentAssetID, asset.GroupType, asset.Owner, asset.ID);

            if (asset.ProjectCode.HasValue)
            {
                var project = new ProjectDao().ViewDetail(asset.ProjectCode.Value);
                if (project != null)
                {
                    ViewBag.ProjectName = project.Name;
                }
            }

            return View(asset);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Asset asset, HttpPostedFileBase imageAsset)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (imageAsset != null)
                    {
                        var imgAsset = AssetsDao.SaveUploadedFile(imageAsset);
                        asset.ImagePath = imgAsset;
                    }
                    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                    string currentUser =  session.UserID;
                    var result = _dao.Update(asset, currentUser);
                    if (result)
                    {
                        return RedirectToAction("Edit", new {id = asset.ID});
                    }
                    ModelState.AddModelError("", "Cập nhật tài sản thất bại");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }
            SetViewBags(asset.ParentAssetID, asset.GroupType, asset.Owner, asset.ID);
            return View(asset);
        }

        [HttpPost]
        public JsonResult AddTransfer(string assetId, string location1, string location2, string receiverCode, bool isMoveOutGate = false)
        {
            try
            {
                var username = (UserLogin)Session[CommonConstants.USER_SESSION];

                // 1. Tạo mới nhật ký điều chuyển (mặc định chưa xác nhận)
                var move = new AssetMove
                {
                    AssetID = assetId,
                    Location1 = location1,
                    Location2 = location2,
                    Owner = receiverCode,
                    CreateBy = username.UserID,
                    CreateDate = DateTime.Now,
                    Comfirm = false,
                    IsMoveOutGate = isMoveOutGate
                };
                new AssetMoveDao().Insert(move);

                // 2. Cập nhật vị trí và người phụ trách hiện tại của tài sản
                var asset = _dao.GetById(assetId);
                if (asset != null)
                {
                    asset.Location = location2;
                    asset.Owner = receiverCode;
                    _dao.Update(asset, username != null ? username.UserID : "");
                }

                return Json(new { status = true, moveId = move.ID, message = "Thêm nhật ký điều chuyển thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult ConfirmTransfer(long moveId)
        {
            try
            {
                var moveDao = new AssetMoveDao();
                var move = moveDao.GetById(moveId);
                if (move != null)
                {
                    move.Comfirm = true;
                    move.ComfirmDate = DateTime.Now;
                    moveDao.Update(move);

                    return Json(new { status = true, message = "Xác nhận đã nhận bàn giao tài sản thành công!" });
                }
                return Json(new { status = false, message = "Không tìm thấy bản ghi điều chuyển!" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Delete(string id)
        {
            try
            {
                var result = _dao.Delete(id);
                return Json(new { status = result });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        private void SetViewBags(string selectedParentId = null, string selectedGroupType = null, string selectedOwner = null, string currentAssetId = null)
        {
            var parents = new List<Asset>();
            if (!string.IsNullOrEmpty(selectedParentId))
            {
                var parent = _dao.GetById(selectedParentId);
                if (parent != null)
                {
                    parents.Add(parent);
                }
            }
            ViewBag.ParentAssets = new SelectList(parents.Select(x => new { ID = x.ID, Name = x.ID + " - " + x.AssetName }), "ID", "Name", selectedParentId);

            var categories = new List<SelectListItem>
            {
                new SelectListItem { Text = "TSCĐ hữu hình", Value = "TSCĐ hữu hình" },
                new SelectListItem { Text = "TSCĐ vô hình", Value = "TSCĐ vô hình" },
                new SelectListItem { Text = "CCDC", Value = "CCDC" }
            };
            ViewBag.AssetCategories = new SelectList(categories, "Value", "Text", selectedGroupType);

            // Lấy danh sách bộ phận sử dụng theo PersonalGroup
            var personalGroupDao = new PersonalGroupDao();
            var depts = personalGroupDao.ListPersonalGroupsDropdown();
            ViewBag.Departments = new SelectList(depts, "ID", "Name");

            var ownersList = new List<object>();
            if (!string.IsNullOrEmpty(selectedOwner))
            {
                var personalDao = new PersonalDao();
                var owner = personalDao.ViewDetail(selectedOwner);
                if (owner != null)
                {
                    string groupName = "";
                    try
                    {
                        groupName = new PersonalGroupDao().GetGroupName(owner.GroupID);
                    }
                    catch {}
                    ownersList.Add(new { ID = owner.ID, Name = owner.Name + " - " + groupName });
                }
            }
            ViewBag.Owners = new SelectList(ownersList, "ID", "Name", selectedOwner);
        }

        [HttpGet]
        public JsonResult SearchItems(string q)
        {
            try
            {
                var items = new ItemDao().Search(q);
                var result = items.Select(x => new { id = x.ID, text = x.ID + " - " + x.Name });
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult SearchOwners(string q)
        {
            try
            {
                var personalDao = new PersonalDao();
                var list = personalDao.FindNameNV(q);
                var result = list.Select(x => new { id = x.ItemId, text = x.ItemId + " - " + x.ItemName });
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDepartmentSep2(string deptName)
        {
            try
            {
                var personalGroupDao = new PersonalGroupDao();
                var result = personalGroupDao.GetSep2ByDept(deptName);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult SearchParentAssets(string q, string currentAssetId)
        {
            try
            {
                var list = new AssetsDao().SearchParentAssets(q, currentAssetId);
                var result = list.Select(x => new { id = x.ID, text = x.ID + " - " + x.AssetName });
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AddUpgrade(string assetId, string itemId, string reason, int? cost)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var upgrade = new AssetItem
                {
                    AssetID = assetId,
                    ItemID = itemId,
                    Reason = reason,
                    Cost = cost,
                    CreateBy = session != null ? session.UserID : "Admin"
                };

                var id = new AssetItemDao().Insert(upgrade);
                var itemName = new ItemDao().GetName(itemId) ?? "Không xác định";

                return Json(new { 
                    status = true, 
                    upgradeId = id, 
                    itemName = itemName,
                    createBy = upgrade.CreateBy,
                    message = "Thêm lịch sử nâng cấp thành công!" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddAssetComponer(string assetId, string itemId, long? proCode, long? po, string poLine, int? idFast)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                string currentUser = session != null ? session.UserID : "System";

                var componer = new AssetComponer
                {
                    IDAsset = assetId,
                    ItemID = itemId,
                    ProCode = proCode,
                    PO = po,
                    POLine = poLine,
                    IDFast = idFast,
                    CreateBy = currentUser,
                    CreateDate = DateTime.Now
                };

                var id = new AssetComponerDao().Insert(componer);
                var itemName = new ItemDao().GetName(itemId) ?? "Không xác định";

                return Json(new { 
                    status = true, 
                    componerId = id, 
                    itemName = itemName,
                    createBy = componer.CreateBy,
                    message = "Thêm thành phần tài sản thành công!" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAssetComponers(string assetId)
        {
            try
            {
                var result = new AssetComponerDao().ListByAssetId(assetId);
                return Json(new { status = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        public JsonResult GetChildAssets(string assetId)
        {
            try
            {
                var result = _dao.ListChildAssetsDto(assetId);
                return Json(new { status = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAssetUpgrades(string assetId)
        {
            try
            {
                var result = new AssetItemDao().ListUpgradesDto(assetId);
                return Json(new { status = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetTransferLogs(string assetId)
        {
            try
            {
                var result = new AssetMoveDao().ListTransferLogsDto(assetId);
                return Json(new { status = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAssetHistory(string assetId, int page = 1, int pageSize = 30)
        {
            try
            {
                bool hasMore;
                var pagedHistory = new LogHistoryDao().GetAssetHistoryDto(assetId, page, pageSize, out hasMore);
                return Json(new { status = true, data = pagedHistory, hasMore = hasMore }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: /Asset/TransactionHistory - Trang lịch sử giao dịch tài sản
        public ActionResult TransactionHistory(string searchString, int? month, int? year, int page = 1, int pageSize = 20)
        {
            int totalCount;
            var transactions = _dao.GetAllTransactions(page, pageSize, searchString, month, year, out totalCount);
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchString = searchString;
            ViewBag.SelectedMonth = month;
            ViewBag.SelectedYear = year;
            return View(transactions);
        }

        // GET: /Asset/ExportExcel - Xuất danh sách tài sản ra file Excel
        [HttpGet]
        public ActionResult ExportExcel()
        {
            var data = _dao.GetAssetsForExport();
            
            // Lấy tất cả tên bộ phận để map ID -> Name khi xuất Excel
            var deptIds = data.Where(x => !string.IsNullOrEmpty(x.Department)).Select(x => x.Department).Distinct().ToList();
            var deptDict = new PersonalGroupDao().GetDeptNamesMapping(deptIds);

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Danh sách tài sản");

                // Header
                ws.Cells["A1"].Value = "BÁO CÁO DANH SÁCH TÀI SẢN";
                ws.Cells["A1:T1"].Merge = true;
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;
                ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                ws.Cells["A2"].Value = "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                // Tiêu đề cột (row 4)
                string[] headers = {
                    "Mã TS", "Mã Dự Án", "Loại tài sản", "Dòng máy", "Model", "Serial Number",
                    "Số PO", "Dòng PO", "Trạng thái", "Vị trí lắp đặt", "Bộ phận", "Mô tả",
                    "Ngày mua", "Bảo hành đến", "ID KT", "Người phụ trách", "Ngày tạo",
                    "Năm sản xuất (YOM)", "Nhà sản xuất", "Owner Handle"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[4, i + 1].Value = headers[i];
                }
                ws.Row(4).Style.Font.Bold = true;
                ws.Row(4).Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Row(4).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 122, 204));
                ws.Row(4).Style.Font.Color.SetColor(System.Drawing.Color.White);

                // Dữ liệu
                int row = 5;
                foreach (var item in data)
                {
                    ws.Cells[row, 1].Value = item.AssetCode;
                    ws.Cells[row, 2].Value = item.ProjectCode;
                    ws.Cells[row, 3].Value = item.GroupType;
                    ws.Cells[row, 4].Value = item.Type;
                    ws.Cells[row, 5].Value = item.Model;
                    ws.Cells[row, 6].Value = item.SerialNumber;
                    ws.Cells[row, 7].Value = item.PO;
                    ws.Cells[row, 8].Value = item.POLine;
                    ws.Cells[row, 9].Value = item.Status;
                    ws.Cells[row, 10].Value = item.Location;

                    string deptName = item.Department;
                    if (!string.IsNullOrEmpty(item.Department) && deptDict.ContainsKey(item.Department))
                    {
                        deptName = deptDict[item.Department];
                    }
                    ws.Cells[row, 11].Value = deptName;

                    ws.Cells[row, 12].Value = item.Decription;
                    ws.Cells[row, 13].Value = item.PurchaseDate.HasValue ? item.PurchaseDate.Value.ToString("dd/MM/yyyy") : "";
                    ws.Cells[row, 14].Value = item.WarrantyExpiry.HasValue ? item.WarrantyExpiry.Value.ToString("dd/MM/yyyy") : "";
                    ws.Cells[row, 15].Value = item.IDKT;
                    ws.Cells[row, 16].Value = item.Owner;
                    ws.Cells[row, 17].Value = item.CreatedDate.ToString("dd/MM/yyyy");
                    ws.Cells[row, 18].Value = item.YOM;
                    ws.Cells[row, 19].Value = item.Manufacturer;
                    ws.Cells[row, 20].Value = item.OwnerHandle;
                    row++;
                }

                // Autofit và border
                ws.Cells[4, 1, row - 1, headers.Length].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                ws.Cells[4, 1, row - 1, headers.Length].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                ws.Cells[4, 1, row - 1, headers.Length].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                ws.Cells[4, 1, row - 1, headers.Length].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                ws.Cells[1, 1, row, headers.Length].AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string fileName = "DanhSachTaiSan_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        [HttpGet]
        public JsonResult SearchProjects(string q)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                string currentUser = session != null ? session.UserName : "";

                var projectDao = new ProjectDao();
                var list = projectDao.SearchProjectsForUser(currentUser, q);
                var result = list.Select(x => new { id = x.ID, text = x.Name });
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetProjectDetail(long id)
        {
            try
            {
                var project = new ProjectDao().ViewDetail(id);
                if (project != null)
                {
                    return Json(new { status = true, id = project.ID, name = (string.IsNullOrEmpty(project.Code) ? "" : project.Code + " - ") + project.Name }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { status = false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: /Asset/GateControl - View bảo vệ kiểm tra tài sản ra/vào cổng
        [HttpGet]
        public ActionResult GateControl(string searchString, int page = 1, int pageSize = 15)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Login", "Login");
            }

            int totalCount;
            var transfers = new AssetMoveDao().ListGateTransfers(searchString, page, pageSize, out totalCount);

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchString = searchString;
            ViewBag.user = session.UserID;
            return View(transfers);
        }

        // POST: /Asset/GuardCheckOut - Bảo vệ xác nhận tài sản ra cổng
        [HttpPost]
        public JsonResult GuardCheckOut(long moveId)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                string guardUser = session != null ? session.UserID : "Guard";

                var result = new AssetMoveDao().GuardCheckOut(moveId, guardUser);
                if (result)
                {
                    return Json(new { status = true, message = "Xác nhận tài sản ra cổng thành công!" });
                }
                return Json(new { status = false, message = "Không tìm thấy bản ghi điều chuyển!" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // POST: /Asset/GuardCheckIn - Bảo vệ xác nhận tài sản vào cổng
        [HttpPost]
        public JsonResult GuardCheckIn(long moveId)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                string guardUser = session != null ? session.UserID : "Guard";

                var result = new AssetMoveDao().GuardCheckIn(moveId, guardUser);
                if (result)
                {
                    return Json(new { status = true, message = "Xác nhận tài sản vào cổng thành công!" });
                }
                return Json(new { status = false, message = "Không tìm thấy bản ghi điều chuyển!" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // GET: /Asset/ApproveIndex - Trang danh sách tài sản chờ duyệt
        public ActionResult ApproveIndex(string searchString, string status, string position = null, string costcenter = null)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var model = _dao.ListAllPendingApproval(searchString, status, position, costcenter);
            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.Position = position;
            ViewBag.CostCenter = costcenter;

            var ownerIds = model.Where(x => !string.IsNullOrEmpty(x.Owner)).Select(x => x.Owner).Distinct().ToList();
            var personalDao = new PersonalDao();
            ViewBag.OwnerDetails = personalDao.GetOwnerDetails(ownerIds);

            // Tải danh sách bộ phận cho bộ lọc Cost Center
            var personalGroupDao = new PersonalGroupDao();
            var depts = personalGroupDao.ListPersonalGroupsDropdown();
            ViewBag.Departments = new SelectList(depts, "ID", "Name", costcenter);

            // Ánh xạ tên bộ phận hiển thị trên danh sách
            var deptIds = model.Where(x => !string.IsNullOrEmpty(x.Department)).Select(x => x.Department).Distinct().ToList();
            ViewBag.DepartmentDetails = personalGroupDao.GetDeptNamesMapping(deptIds);

            return View(model);
        }

        [HttpGet]
        public ActionResult Approve(string id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Login", "Login");
            }
            ViewBag.user = session.UserID;

            var asset = _dao.GetById(id);
            if (asset == null)
            {
                return HttpNotFound();
            }

            if (asset.ProjectCode.HasValue)
            {
                var project = new ProjectDao().ViewDetail(asset.ProjectCode.Value);
                if (project != null)
                {
                    ViewBag.ProjectName = project.Name;
                }
            }

            // Lấy thông tin chi tiết người phụ trách & bộ phận để hiển thị chỉ đọc
            if (!string.IsNullOrEmpty(asset.Owner))
            {
                var personal = new PersonalDao().ViewDetail(asset.Owner);
                if (personal != null)
                {
                    ViewBag.OwnerName = personal.Name;
                }
            }

            if (!string.IsNullOrEmpty(asset.Department))
            {
                try
                {
                    var personalGroup = new PersonalGroupDao().ViewDetail(Convert.ToInt64(asset.Department));
                    if (personalGroup != null)
                    {
                        ViewBag.DepartmentName = personalGroup.Name;
                    }
                }
                catch {}
            }

            return View(asset);
        }

        [HttpPost]
        public JsonResult SubmitApprove(string assetId, string type, string idKT)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                if (session == null)
                {
                    return Json(new { status = false, message = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại!" });
                }

                string message;
                bool result = _dao.ApproveAsset(assetId, type, idKT, session, out message);
                return Json(new { status = result, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SubmitReject(string assetId, string type, string rejectNote)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                if (session == null)
                {
                    return Json(new { status = false, message = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại!" });
                }

                string message;
                bool result = _dao.RejectAsset(assetId, type, rejectNote, session, out message);
                return Json(new { status = result, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
