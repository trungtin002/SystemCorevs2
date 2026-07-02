using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net.PeerToPeer;
using System.Text;
using System.Threading.Tasks;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace Model.Dao
{
    public class LogHistoryDao
    {
        DataAccess db = null;
        public LogHistoryDao() 
        {
            db = new DataAccess();
        }

        // Bổ sung hàm Insert để ghi nhận lịch sử tùy biến (lưu thời gian đọc tài liệu trước khi thi)
        public void Insert(LogHistory item)
        {
            db.LogHistories.Add(item);
            db.SaveChanges();
        }

        public void LogAllChanges<T>(string tableName, string typeId, T oldObj, T newObj, string user)
        {
            var props = typeof(T).GetProperties();
            if (newObj == null) return;

            foreach (var prop in props)
            {
                var oldValue = prop.GetValue(oldObj)?.ToString();
                var newValue = prop.GetValue(newObj)?.ToString();

                if (oldValue != newValue && newValue != null)
                {
                    db.LogHistories.Add(new LogHistory
                    {
                        Type = tableName,
                        TypeID = typeId.ToString(),
                        ColumnName = prop.Name,
                        OldValue = oldValue,
                        NewValue = newValue,
                        UpdateBy = user,
                        UpdateDate = DateTime.Now
                    });
                }
            }
            db.SaveChanges();
        }

        /// <summary>
        /// Lấy danh sách log chỉnh sửa tài sản — AsNoTracking + giới hạn 100 bản ghi gần nhất
        /// </summary>
        public List<LogHistory> GetAssetEditLogs(string assetId)
        {
            try
            {
                // AsNoTracking: chỉ đọc, không cần EF theo dõi entity
                // Giới hạn 100 bản ghi để tránh nạp vô hạn vào RAM
                return db.LogHistories.AsNoTracking()
                    .Where(x => x.Type == "Asset" && x.TypeID == assetId && x.ColumnName != "Location")
                    .OrderByDescending(x => x.UpdateDate)
                    .Take(100)
                    .ToList();
            }
            catch { return new List<LogHistory>(); }
        }

        /// <summary>
        /// Lấy lịch sử hoạt động tài sản có phân trang — đã tối ưu loại bỏ N+1 query
        /// bằng cách batch resolve tên Owner và ParentAsset trước khi xử lý từng bản ghi
        /// </summary>
        public object GetAssetHistoryDto(string assetId, int page, int pageSize, out bool hasMore)
        {
            var rawLogs = GetAssetEditLogs(assetId);

            // --- Batch resolve tên để loại bỏ N+1 query ---
            // 1. Gom tất cả Owner ID cần tra tên trong edit logs (1 lần duy nhất)
            var logOwnerIds = rawLogs
                .Where(x => x.ColumnName == "Owner")
                .SelectMany(x => new[] { x.OldValue, x.NewValue })
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            // 2. Gom tất cả ParentAssetID cần tra tên
            var parentAssetIds = rawLogs
                .Where(x => x.ColumnName == "ParentAssetID")
                .SelectMany(x => new[] { x.OldValue, x.NewValue })
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            // 3. Batch query tên Owner một lần cho tất cả edit logs
            var ownerNameDict = logOwnerIds.Count > 0
                ? new PersonalDao().GetNamesByIds(logOwnerIds)
                : new Dictionary<string, string>();

            // 4. Batch query tên ParentAsset một lần cho tất cả edit logs
            var parentAssetDict = parentAssetIds.Count > 0
                ? db.Assets.AsNoTracking()
                    .Where(x => parentAssetIds.Contains(x.ID))
                    .Select(x => new { x.ID, x.AssetName })
                    .ToDictionary(x => x.ID, x => x.AssetName)
                : new Dictionary<string, string>();

            // 5. Chuyển đổi edit logs sang ViewModel (không gọi DB từng bản ghi nữa)
            var editLogs = rawLogs
                .Select(x => new AssetActivityViewModel
                {
                    ActivityType = "Edit",
                    Title = "Chỉnh sửa thông tin tài sản",
                    Detail = GetEditDetailText(x.ColumnName, x.OldValue, x.NewValue, ownerNameDict, parentAssetDict),
                    UpdateBy = x.UpdateBy,
                    UpdateDate = x.UpdateDate
                }).ToList();

            var upgrades = new AssetItemDao().ListByAssetId(assetId)
                .Select(x => new AssetActivityViewModel
                {
                    ActivityType = "Upgrade",
                    Title = "Nâng cấp thiết bị: " + (x.ItemName ?? "Không xác định"),
                    Detail = $"Lý do: {x.Reason} - Mã TB: {x.ItemID} - Chi phí: {(x.Cost.HasValue ? x.Cost.Value.ToString("N0") + "đ" : "0đ")}",
                    UpdateBy = x.CreateBy,
                    UpdateDate = x.CreateDate ?? DateTime.Now
                }).ToList();

            var moveList = new AssetMoveDao().ListByAssetId(assetId);

            // Batch resolve tên người nhận cho danh sách điều chuyển
            var moveOwnerIds = moveList.Select(x => x.Owner).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var movePersonDict = moveOwnerIds.Count > 0
                ? new PersonalDao().GetNamesByIds(moveOwnerIds)
                : new Dictionary<string, string>();

            var moves = moveList
                .Select(x => new AssetActivityViewModel
                {
                    ActivityType = "Move",
                    Title = $"Điều chuyển: {x.Location1} -> {x.Location2}",
                    Detail = $"Người nhận: {(!string.IsNullOrEmpty(x.Owner) && movePersonDict.ContainsKey(x.Owner) ? movePersonDict[x.Owner] : x.Owner)} - Trạng thái: {(x.Comfirm ? "Đã nhận" : "Chờ nhận")}",
                    UpdateBy = x.CreateBy,
                    UpdateDate = x.CreateDate
                }).ToList();

            var componers = new AssetComponerDao().ListByAssetId(assetId)
                .Select(x => new AssetActivityViewModel
                {
                    ActivityType = "Component",
                    Title = "Thêm thành phần tài sản: " + (x.ItemName ?? "Không xác định"),
                    Detail = $"Mã linh kiện: {x.ItemID}"
                             + (x.ProCode.HasValue ? $" - Mã dự án: {x.ProCode}" : "")
                             + (x.PO.HasValue ? $" - Số PO: {x.PO}" : "")
                             + (!string.IsNullOrEmpty(x.POLine) ? $" - Dòng PO: {x.POLine}" : "")
                             + (x.IDFast.HasValue ? $" - ID Fast: {x.IDFast}" : ""),
                    UpdateBy = x.CreateBy,
                    UpdateDate = x.CreateDate ?? DateTime.Now
                }).ToList();

            // Gộp và phân trang sau khi đã có tất cả dữ liệu từ 4 nguồn
            var allHistory = editLogs
                .Concat(upgrades)
                .Concat(moves)
                .Concat(componers)
                .OrderByDescending(x => x.UpdateDate)
                .ToList();

            var pagedHistory = allHistory
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.ActivityType,
                    x.Title,
                    x.Detail,
                    x.UpdateBy,
                    FormattedDate = x.UpdateDate.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();

            hasMore = allHistory.Count > (page * pageSize);
            return pagedHistory;
        }

        /// <summary>
        /// Lấy tên nhân viên từ pre-loaded dictionary (tránh N+1 query)
        /// </summary>
        private string GetPersonalNameFromDict(string id, Dictionary<string, string> nameDict)
        {
            if (string.IsNullOrEmpty(id)) return "Không xác định";
            return nameDict.ContainsKey(id) ? nameDict[id] : id;
        }

        /// <summary>
        /// Xây dựng text mô tả thay đổi — nhận pre-loaded dictionaries để tránh N+1 query
        /// </summary>
        private string GetEditDetailText(
            string columnName, string oldValue, string newValue,
            Dictionary<string, string> ownerNameDict,
            Dictionary<string, string> parentAssetDict)
        {
            string colNameVi = columnName;
            switch (columnName)
            {
                case "AssetName": colNameVi = "Tên tài sản"; break;
                case "AssetCode": colNameVi = "Mã tài sản"; break;
                case "ParentAssetID": colNameVi = "Tài sản cha"; break;
                case "Owner": colNameVi = "Người chịu trách nhiệm"; break;
                case "Status": colNameVi = "Trạng thái hoạt động"; break;
                case "Location": colNameVi = "Vị trí thực tế"; break;
                case "GroupType": colNameVi = "Loại tài sản"; break;
                case "PurchaseDate": colNameVi = "Ngày mua"; break;
                case "PurchaseCost": colNameVi = "Nguyên giá"; break;
                case "WarrantyExpiry": colNameVi = "Bảo hành đến"; break;
                case "ImagePath": colNameVi = "Hình ảnh"; break;
                case "QRNote": colNameVi = "Mô tả"; break;
                case "IDKT": colNameVi = "ID Fast (Kế toán)"; break;
                case "PRCode": colNameVi = "Mã PR"; break;
            }

            if (columnName == "ParentAssetID")
            {
                // Dùng pre-loaded dict thay vì query DB từng bản ghi
                string oldName = (!string.IsNullOrEmpty(oldValue) && parentAssetDict.ContainsKey(oldValue))
                    ? parentAssetDict[oldValue] : "Không có";
                string newName = (!string.IsNullOrEmpty(newValue) && parentAssetDict.ContainsKey(newValue))
                    ? parentAssetDict[newValue] : "Không có";
                return $"Thay đổi {colNameVi} từ '{oldName}' thành '{newName}'";
            }
            if (columnName == "Owner")
            {
                // Dùng pre-loaded dict thay vì query DB từng bản ghi
                string oldName = GetPersonalNameFromDict(oldValue, ownerNameDict);
                string newName = GetPersonalNameFromDict(newValue, ownerNameDict);
                return $"Thay đổi {colNameVi} từ '{oldName}' thành '{newName}'";
            }
            if (columnName == "PurchaseCost")
            {
                decimal oldCost, newCost;
                string oldCostStr = decimal.TryParse(oldValue, out oldCost) ? oldCost.ToString("N0") + "đ" : "0đ";
                string newCostStr = decimal.TryParse(newValue, out newCost) ? newCost.ToString("N0") + "đ" : "0đ";
                return $"Thay đổi {colNameVi} từ '{oldCostStr}' thành '{newCostStr}'";
            }
            if (columnName == "PurchaseDate" || columnName == "WarrantyExpiry")
            {
                DateTime oldD, newD;
                string oldDateStr = DateTime.TryParse(oldValue, out oldD) ? oldD.ToString("dd/MM/yyyy") : "Trống";
                string newDateStr = DateTime.TryParse(newValue, out newD) ? newD.ToString("dd/MM/yyyy") : "Trống";
                return $"Thay đổi {colNameVi} từ '{oldDateStr}' thành '{newDateStr}'";
            }


            return $"Thay đổi {colNameVi} từ '{(string.IsNullOrEmpty(oldValue) ? "Trống" : oldValue)}' thành '{(string.IsNullOrEmpty(newValue) ? "Trống" : newValue)}'";
        }
    }
}
