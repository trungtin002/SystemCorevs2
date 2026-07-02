using Model.EF;
using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Model.Dao
{
    public class AssetsDao
    {
        private DataAccess db = null;

        public AssetsDao()
        {
            db = new DataAccess();
        }

        public string Insert(Asset entity , HttpPostedFileBase imageAsset)
        {
            if(imageAsset != null)
            {
                var imgAsset = SaveUploadedFile(imageAsset);
                entity.ImagePath = imgAsset;
            }
            if (string.IsNullOrEmpty(entity.ID))
            {
                // Sinh ID theo định dạng FA000001 (FA + 6 chữ số)
                string prefix = "FA";
                int nextNumber = 1;

                // Lấy ID lớn nhất bắt đầu bằng "FA" từ database (sử dụng AsNoTracking và Projection để tối ưu hóa)
                var maxId = db.Assets
                    .AsNoTracking()
                    .Where(x => x.ID.StartsWith(prefix))
                    .OrderByDescending(x => x.ID)
                    .Select(x => x.ID)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(maxId))
                {
                    // Lấy phần số sau tiền tố "FA"
                    string numberPart = maxId.Substring(prefix.Length);
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                entity.ID = string.Format("{0}{1:D6}", prefix, nextNumber);
            }
            entity.CreatedDate = DateTime.Now;
            db.Assets.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }

        public bool Update(Asset entity, string user )
        {
            try
            {
                var asset = db.Assets.Find(entity.ID);
                if (asset != null)
                {
                    // 1. Lưu lại Vị trí mới thực tế
                    string newLocation = entity.Location;

                    // 2. Gán tạm thời vị trí đối tượng mới bằng vị trí cũ để bỏ qua ghi nhận Location trong LogHistory
                    entity.Location = asset.Location;

                    // 3. Ghi log các thay đổi chi tiết trước khi cập nhật
                    var logDao = new LogHistoryDao();
                    logDao.LogAllChanges("Asset", asset.ID.ToString(), asset, entity, user);

                    // 4. Khôi phục lại Vị trí mới chính xác để lưu vào DB
                    entity.Location = newLocation;

                    // 5. Cập nhật các trường
                    asset.ProjectCode = entity.ProjectCode;
                    asset.AssetName = entity.AssetName;
                    asset.Model = entity.Model;
                    asset.SerialNumber = entity.SerialNumber;
                    asset.GroupType = entity.GroupType;
                    asset.Type = entity.Type;
                    asset.PO = entity.PO;
                    asset.POLine = entity.POLine;
                    asset.Status = entity.Status;
                    asset.Location = entity.Location;
                    asset.Department = entity.Department;
                    asset.ParentAssetID = entity.ParentAssetID;
                    asset.Decription = entity.Decription;
                    asset.PurchaseDate = entity.PurchaseDate;
                    asset.WarrantyExpiry = entity.WarrantyExpiry;
                    asset.IDKT = entity.IDKT;
                    asset.Owner = entity.Owner;
                    asset.ImagePath = entity.ImagePath;
                    asset.YOM = entity.YOM;
                    asset.Manufacturer = entity.Manufacturer;
                    asset.OwnerHandle = entity.OwnerHandle;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Phê duyệt tài sản theo cấp bậc và vai trò (PM, Owner, Finance)
        /// Yêu cầu bắt buộc nhập IDKT trước khi phê duyệt.
        /// </summary>
        public bool ApproveAsset(string assetId, string type, string idKT, Model.Code.UserLogin session, out string message)
        {
            message = "";
            try
            {
                var asset = db.Assets.Find(assetId);
                if (asset == null)
                {
                    message = "Không tìm thấy tài sản.";
                    return false;
                }

                if (type == "PM")
                {
                    // PM duyệt dựa theo permission với quyền ProjectManager
                    var hasPermission = new PermissionDao().CheckPermissionPRO("ProjectManager", session.UserName);
                    if (!hasPermission)
                    {
                        message = "Bạn không có quyền ProjectManager để phê duyệt.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    // Duyệt lại: xoá note cũ nếu có
                    asset.PMApprove = true;
                    asset.PMApproveBy = session.UserName;
                    asset.PMApproveDate = DateTime.Now;
                    asset.PMRejectNote = null;
                }
                else if (type == "Owner")
                {
                    // Người được chọn là phụ trách tài sản đó duyệt
                    if (string.IsNullOrEmpty(asset.Owner) || session.UserID != asset.Owner)
                    {
                        message = "Chỉ người phụ trách tài sản mới có quyền phê duyệt cấp này.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    asset.OwnerApprove = true;
                    asset.OwnerApproveBy = session.UserName;
                    asset.OwnerApproveDate = DateTime.Now;
                    asset.OwnerRejectNote = null;
                }
                else if (type == "Finance")
                {
                    // Trước khi duyệt Finance, bắt buộc phải nhập IDKT (Mã Fast)
                    if (string.IsNullOrEmpty(idKT))
                    {
                        message = "Vui lòng nhập Mã FAST (IDKT) trước khi phê duyệt cấp Finance Project.";
                        return false;
                    }

                    // Quyền FinanceProject duyệt
                    var hasPermission = new PermissionDao().CheckPermissionPRO("FinanceProject", session.UserName);
                    if (!hasPermission)
                    {
                        message = "Bạn không có quyền FinanceProject để phê duyệt.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    asset.FinanceApprove = true;
                    asset.FinanceApproveBy = session.UserName;
                    asset.FinanceApproveDate = DateTime.Now;
                    asset.FinanceRejectNote = null;
                }
                else
                {
                    message = "Loại phê duyệt không hợp lệ.";
                    return false;
                }

                // Cập nhật IDKT nếu người dùng có nhập vào
                if (!string.IsNullOrEmpty(idKT))
                {
                    asset.IDKT = idKT;
                }

                db.SaveChanges();
                message = "Phê duyệt thành công.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi hệ thống: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Từ chối phê duyệt tài sản theo cấp bậc và vai trò (PM, Owner, Finance)
        /// Ghi lại lý do từ chối và reset trạng thái duyệt tương ứng.
        /// </summary>
        public bool RejectAsset(string assetId, string type, string rejectNote, Model.Code.UserLogin session, out string message)
        {
            message = "";
            try
            {
                var asset = db.Assets.Find(assetId);
                if (asset == null)
                {
                    message = "Không tìm thấy tài sản.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(rejectNote))
                {
                    message = "Vui lòng nhập lý do từ chối.";
                    return false;
                }

                if (type == "PM")
                {
                    // Kiểm tra quyền ProjectManager
                    var hasPermission = new PermissionDao().CheckPermissionPRO("ProjectManager", session.UserName);
                    if (!hasPermission)
                    {
                        message = "Bạn không có quyền ProjectManager để từ chối.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    asset.PMApprove = false;
                    asset.PMApproveBy = null;
                    asset.PMApproveDate = null;
                    asset.PMRejectNote = rejectNote.Trim();
                }
                else if (type == "Owner")
                {
                    // Chỉ người phụ trách tài sản mới có quyền từ chối cấp này
                    if (string.IsNullOrEmpty(asset.Owner) || session.UserID != asset.Owner)
                    {
                        message = "Chỉ người phụ trách tài sản mới có quyền từ chối cấp này.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    asset.OwnerApprove = false;
                    asset.OwnerApproveBy = null;
                    asset.OwnerApproveDate = null;
                    asset.OwnerRejectNote = rejectNote.Trim();
                }
                else if (type == "Finance")
                {
                    // Kiểm tra quyền FinanceProject
                    var hasPermission = new PermissionDao().CheckPermissionPRO("FinanceProject", session.UserName);
                    if (!hasPermission)
                    {
                        message = "Bạn không có quyền FinanceProject để từ chối.";
                        return false;
                    }
                    // null=chưa duyệt | false=từ chối | true=đã duyệt
                    asset.FinanceApprove = false;
                    asset.FinanceApproveBy = null;
                    asset.FinanceApproveDate = null;
                    asset.FinanceRejectNote = rejectNote.Trim();
                }
                else
                {
                    message = "Loại từ chối không hợp lệ.";
                    return false;
                }

                db.SaveChanges();
                message = "Từ chối phê duyệt thành công.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi hệ thống: " + ex.Message;
                return false;
            }
        }


        public bool Delete(string id)
        {
            try
            {
                var asset = db.Assets.Find(id);
                if (asset != null)
                {
                    db.Assets.Remove(asset);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Asset> ListAll()
        {
            return db.Assets.OrderByDescending(x => x.CreatedDate).ToList();
        }

        public Asset GetById(string id)
        {
            return db.Assets.FirstOrDefault(x => x.ID == id);
        }

        public List<Asset> ListParentAssets()
        {
            return db.Assets.Where(x => x.ParentAssetID == null).OrderByDescending(x => x.CreatedDate).ToList();
        }

        public List<Asset> ListByParentId(string parentId)
        {
            return db.Assets.Where(x => x.ParentAssetID == parentId).OrderByDescending(x => x.CreatedDate).ToList();
        }

        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/Asset")
        {
            if (file == null || file.ContentLength == 0)
                return null;


            string originalFileName = Path.GetFileName(file.FileName);


            string extension = Path.GetExtension(originalFileName);


            string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);


            string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");


            string safeFileName = cleanName + extension;


            string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);


            string fullPath = Path.Combine(folderPath, safeFileName);


            file.SaveAs(fullPath);

            return safeFileName;
        }
        public List<Asset> SearchParentAssets(string q, string currentAssetId)
        {
            try
            {
                var query = db.Assets.Where(x => x.ParentAssetID == null);
                if (!string.IsNullOrEmpty(currentAssetId))
                {
                    query = query.Where(x => x.ID != currentAssetId);
                }
                if (!string.IsNullOrEmpty(q))
                {
                    query = query.Where(x => x.AssetName.Contains(q) || x.ID.Contains(q));
                }
                return query.Take(50).ToList();
            }
            catch { return new List<Asset>(); }
        }
        public object ListChildAssetsDto(string assetId)
        {
            return db.Assets.AsNoTracking()
                .Where(x => x.ParentAssetID == assetId)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.ID,
                    x.AssetName,
                    x.Status
                })
                .ToList();
        }

        public AssetDashboardViewModel GetDashboardStats(string searchString = null, int? month = null, int? year = null)
        {
            IQueryable<Asset> assets = db.Assets.AsNoTracking();

            if (!string.IsNullOrEmpty(searchString))
            {
                assets = assets.Where(x => x.AssetName.Contains(searchString) || x.ID.Contains(searchString));
            }
            if (year.HasValue)
            {
                assets = assets.Where(x => x.CreatedDate.Year == year.Value);
            }
            if (month.HasValue)
            {
                assets = assets.Where(x => x.CreatedDate.Month == month.Value);
            }

            var totalAssets = assets.Count();
            var activeAssets = assets.Count(x => x.Status == "Active");
            var maintenanceAssets = assets.Count(x => x.Status == "Maintenance" || x.Status == "Inactive");
            var brokenAssets = assets.Count(x => x.Status == "Broken");
            var idleAssets = assets.Count(x => x.Status == "Idle");
            var disposedAssets = assets.Count(x => x.Status == "Disposed");

            // Đếm theo từng Type
            var typeStats = assets
                .GroupBy(x => x.Type ?? "Unknown")
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Type, x => x.Count);

            // Lấy top 8 giao dịch gần nhất (tổng hợp AssetMove + AssetItem + LogHistory Status changes)
            var recentTransactions = GetRecentTransactions(8, month, year, searchString);

            return new AssetDashboardViewModel
            {
                TotalAssets = totalAssets,
                ActiveAssets = activeAssets,
                MaintenanceAssets = maintenanceAssets,
                BrokenAssets = brokenAssets,
                IdleAssets = idleAssets,
                DisposedAssets = disposedAssets,
                AlertCount = brokenAssets + maintenanceAssets,
                AssetTypeStats = typeStats,
                RecentTransactions = recentTransactions
            };
        }

        /// <summary>
        /// Lấy top N giao dịch gần nhất (tổng hợp từ AssetMove, AssetItem, LogHistory) có thể lọc theo tháng năm và từ khóa
        /// </summary>
        public List<DashboardTransactionDto> GetRecentTransactions(int topN, int? month = null, int? year = null, string searchString = null)
        {
            var result = new List<DashboardTransactionDto>();

            // 1. Giao dịch Transfer từ AssetMove (Lọc phía Server-side theo tháng/năm và tìm kiếm)
            var transfersQuery = from m in db.AssetMoves.AsNoTracking()
                             join a in db.Assets.AsNoTracking() on m.AssetID equals a.ID
                             select new
                             {
                                 a.AssetName,
                                 a.ID,
                                 m.Location1,
                                 m.Location2,
                                 m.CreateDate
                             };

            if (year.HasValue)
            {
                transfersQuery = transfersQuery.Where(x => x.CreateDate.Year == year.Value);
            }
            if (month.HasValue)
            {
                transfersQuery = transfersQuery.Where(x => x.CreateDate.Month == month.Value);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                transfersQuery = transfersQuery.Where(x => x.AssetName.Contains(searchString) || x.ID.Contains(searchString));
            }

            var transfers = transfersQuery.OrderByDescending(x => x.CreateDate).Take(topN).ToList();

            result.AddRange(transfers.Select(x => new DashboardTransactionDto
            {
                AssetName = x.AssetName,
                AssetCode = x.ID,
                TransactionType = "Transfer",
                Description = "Di chuyển từ " + x.Location1 + " → " + x.Location2,
                TransactionDate = x.CreateDate,
                FormattedDate = x.CreateDate.ToString("dd-MM-yyyy")
            }));

            // 2. Giao dịch Upgrade từ AssetItem (Lọc phía Server-side theo tháng/năm và tìm kiếm)
            var upgradesQuery = from ai in db.AssetItems.AsNoTracking()
                            join a in db.Assets.AsNoTracking() on ai.AssetID equals a.ID
                            join i in db.Items.AsNoTracking() on ai.ItemID equals i.ID into joinedItems
                            from item in joinedItems.DefaultIfEmpty()
                            select new
                            {
                                a.AssetName,
                                a.ID,
                                ItemName = item != null ? item.Name : "Không xác định",
                                ai.CreateDate
                            };

            if (year.HasValue)
            {
                upgradesQuery = upgradesQuery.Where(x => x.CreateDate.HasValue && x.CreateDate.Value.Year == year.Value);
            }
            if (month.HasValue)
            {
                upgradesQuery = upgradesQuery.Where(x => x.CreateDate.HasValue && x.CreateDate.Value.Month == month.Value);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                upgradesQuery = upgradesQuery.Where(x => x.AssetName.Contains(searchString) || x.ID.Contains(searchString));
            }

            var upgrades = upgradesQuery.OrderByDescending(x => x.CreateDate).Take(topN).ToList();

            result.AddRange(upgrades.Select(x => new DashboardTransactionDto
            {
                AssetName = x.AssetName,
                AssetCode = x.ID,
                TransactionType = "Upgrade",
                Description = "Nâng cấp linh kiện " + x.ItemName,
                TransactionDate = x.CreateDate ?? DateTime.MinValue,
                FormattedDate = x.CreateDate.HasValue ? x.CreateDate.Value.ToString("dd-MM-yyyy") : ""
            }));

            // 3. Giao dịch Status change từ LogHistory (Create, Maintenance, Alert) (Lọc phía Server-side theo tháng/năm)
            var statusLogsQuery = db.LogHistories.AsNoTracking()
                .Where(x => x.Type == "Asset" && x.ColumnName == "Status");

            if (year.HasValue)
            {
                statusLogsQuery = statusLogsQuery.Where(x => x.UpdateDate.Year == year.Value);
            }
            if (month.HasValue)
            {
                statusLogsQuery = statusLogsQuery.Where(x => x.UpdateDate.Month == month.Value);
            }

            var statusLogs = statusLogsQuery.OrderByDescending(x => x.UpdateDate)
                .Take(topN)
                .ToList();

            foreach (var log in statusLogs)
            {
                string assetId = log.TypeID;
                if (string.IsNullOrEmpty(assetId)) continue;

                var asset = db.Assets.AsNoTracking()
                    .Where(a => a.ID == assetId);

                if (!string.IsNullOrEmpty(searchString))
                {
                    asset = asset.Where(a => a.AssetName.Contains(searchString) || a.ID.Contains(searchString));
                }

                var assetInfo = asset.Select(a => new { a.AssetName, a.ID }).FirstOrDefault();
                if (assetInfo == null) continue;

                string txType = "Edit";
                string desc = "Thay đổi trạng thái: " + (log.OldValue ?? "N/A") + " → " + log.NewValue;

                if (log.NewValue == "Broken")
                {
                    txType = "Alert";
                    desc = "Báo lỗi — Cần kiểm tra ngay";
                }
                else if (log.NewValue == "Maintenance" || log.NewValue == "Inactive")
                {
                    txType = "Maintain";
                    desc = "Chuyển sang trạng thái chưa hoạt động";
                }
                else if (log.NewValue == "Active" && string.IsNullOrEmpty(log.OldValue))
                {
                    txType = "Create";
                    desc = "Khởi tạo tài sản mới";
                }

                result.Add(new DashboardTransactionDto
                {
                    AssetName = assetInfo.AssetName,
                    AssetCode = assetInfo.ID,
                    TransactionType = txType,
                    Description = desc,
                    TransactionDate = log.UpdateDate,
                    FormattedDate = log.UpdateDate.ToString("dd-MM-yyyy")
                });
            }

            // Sắp xếp theo ngày mới nhất, lấy top N
            return result.OrderByDescending(x => x.TransactionDate).Take(topN).ToList();
        }

        /// <summary>
        /// Lấy toàn bộ giao dịch có phân trang cho trang TransactionHistory (Lọc phía Server-side theo tìm kiếm và tháng/năm)
        /// </summary>
        public List<DashboardTransactionDto> GetAllTransactions(int page, int pageSize, string searchString, int? month, int? year, out int totalCount)
        {
            // Lấy tất cả giao dịch tối đa 2000 bản ghi đã lọc ở Server-side theo tháng năm
            var allTransactions = GetRecentTransactions(2000, month, year);

            // Lọc theo tên hoặc mã tài sản nếu có
            if (!string.IsNullOrEmpty(searchString))
            {
                var keyword = searchString.Trim().ToLower();
                allTransactions = allTransactions
                    .Where(x => (!string.IsNullOrEmpty(x.AssetName) && x.AssetName.ToLower().Contains(keyword))
                             || (!string.IsNullOrEmpty(x.AssetCode) && x.AssetCode.ToLower().Contains(keyword)))
                    .ToList();
            }

            totalCount = allTransactions.Count;

            // Phân trang bằng Skip/Take
            return allTransactions
                .OrderByDescending(x => x.TransactionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        /// <summary>
        /// Lấy danh sách tài sản cho xuất Excel (Projection chỉ lấy cột cần thiết)
        /// </summary>
        public List<AssetExportDto> GetAssetsForExport()
        {
            return db.Assets.AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new AssetExportDto
                {
                    AssetCode = x.ID,
                    AssetName = x.AssetName,
                    ProjectCode = x.ProjectCode,
                    GroupType = x.GroupType,
                    Type = x.Type,
                    Model = x.Model,
                    SerialNumber = x.SerialNumber,
                    PO = x.PO,
                    POLine = x.POLine,
                    Status = x.Status,
                    Location = x.Location,
                    Department = x.Department,
                    Decription = x.Decription,
                    PurchaseDate = x.PurchaseDate,
                    WarrantyExpiry = x.WarrantyExpiry,
                    IDKT = x.IDKT,
                    Owner = x.Owner,
                    ImagePath = x.ImagePath,
                    CreatedDate = x.CreatedDate,
                    CreatedBy = x.CreatedBy,
                    YOM = x.YOM,
                    Manufacturer = x.Manufacturer,
                    OwnerHandle = x.OwnerHandle
                })
                .ToList();
        }

        // Lọc danh sách tài sản theo chuỗi tìm kiếm và trạng thái (Tối ưu Server-side và AsNoTracking)
        // CHỈ hiển thị các tài sản đã phê duyệt đầy đủ cả 3 cấp
        public List<Asset> ListAllFiltered(string searchString, string status, string position = null, string costcenter = null)
        {
            var query = db.Assets.AsNoTracking().AsQueryable();

            // Chỉ hiển thị các tài sản đã phê duyệt đầy đủ cả 3 cấp
            query = query.Where(x => x.PMApprove == true && x.OwnerApprove == true && x.FinanceApprove == true);

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Inactive" || status == "Maintenance")
                {
                    query = query.Where(x => x.Status == "Maintenance" || x.Status == "Inactive");
                }
                else
                {
                    query = query.Where(x => x.Status == status);
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.AssetName.Contains(searchString) || x.ID.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(position))
            {
                query = query.Where(x => x.Location == position);
            }
            if (!string.IsNullOrEmpty(costcenter))
            {
                query = query.Where(x => x.Department == costcenter);
            }
            return query.OrderByDescending(x => x.CreatedDate).ToList();
        }

        // Lấy danh sách tài sản CHƯA được phê duyệt đầy đủ phục vụ trang duyệt tài sản (Tối ưu Server-side và AsNoTracking)
        public List<Asset> ListAllPendingApproval(string searchString, string status, string position = null, string costcenter = null)
        {
            var query = db.Assets.AsNoTracking().AsQueryable();

            // Lọc các tài sản CHƯA được duyệt đầy đủ
            query = query.Where(x => x.PMApprove != true || x.OwnerApprove != true || x.FinanceApprove != true);

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Inactive" || status == "Maintenance")
                {
                    query = query.Where(x => x.Status == "Maintenance" || x.Status == "Inactive");
                }
                else
                {
                    query = query.Where(x => x.Status == status);
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.AssetName.Contains(searchString) || x.ID.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(position))
            {
                query = query.Where(x => x.Location == position);
            }
            if (!string.IsNullOrEmpty(costcenter))
            {
                query = query.Where(x => x.Department == costcenter);
            }
            return query.OrderByDescending(x => x.CreatedDate).ToList();
        }
    }
}
