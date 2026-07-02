namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Collections.Generic;


    [Table("Asset")]
    public class Asset
    {
        [Key]
        public string ID { get; set; }

        public long? ProjectCode { get; set; }

        // Thông tin cơ bản
        public string AssetName { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string GroupType { get; set; }
        public string Type { get; set; }
        public long? PO { get; set; }
        public int? POLine { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }

        // Quan hệ cha (cụm máy)
        public string ParentAssetID { get; set; }
        public Asset ParentAsset { get; set; }
        public ICollection<Asset> ChildAssets { get; set; }

        public string Decription { get; set; } // Phục vụ thuộc tính mô tả chi tiết trong CSDL (Decription nvarchar(max))

        // Ngày & chi phí
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyExpiry { get; set; }

        public string IDKT { get; set; }
        public string Owner { get; set; }
        public string ImagePath { get; set; }

        // Hệ thống
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; }
        public int? YOM { get; set; }
        public string Manufacturer { get; set; }
        public string OwnerHandle { get; set; }

        // Thuộc tính phê duyệt & IDFast
        public bool? PMApprove { get; set; }
        public string PMApproveBy { get; set; }
        public DateTime? PMApproveDate { get; set; }

        public bool? OwnerApprove { get; set; }
        public string OwnerApproveBy { get; set; }
        public DateTime? OwnerApproveDate { get; set; }

        public bool? FinanceApprove { get; set; }
        public string FinanceApproveBy { get; set; }
        public DateTime? FinanceApproveDate { get; set; }

        // Lý do từ chối (trạng thái từ chối dùng XxxApprove = false)
        public string PMRejectNote { get; set; }
        public string OwnerRejectNote { get; set; }
        public string FinanceRejectNote { get; set; }
    }

    public class AssetActivityViewModel
    {
        public string ActivityType { get; set; } // "Edit", "Upgrade", "Move"
        public string Title { get; set; }
        public string Detail { get; set; }
        public string UpdateBy { get; set; }
        public DateTime UpdateDate { get; set; }
    }

    public class AssetDashboardViewModel
    {
        public int TotalAssets { get; set; }
        public int ActiveAssets { get; set; }
        public int MaintenanceAssets { get; set; }
        public int BrokenAssets { get; set; }
        public int IdleAssets { get; set; }
        public int DisposedAssets { get; set; }

        // Số cảnh báo (Broken + Maintenance)
        public int AlertCount { get; set; }

        // Top 8 giao dịch gần nhất
        public List<DashboardTransactionDto> RecentTransactions { get; set; }

        // Đếm số lượng theo từng Asset.Type
        public Dictionary<string, int> AssetTypeStats { get; set; }
    }

    // DTO cho giao dịch hiển thị trên Dashboard
    public class DashboardTransactionDto
    {
        public string AssetName { get; set; }
        public string AssetCode { get; set; }
        public string TransactionType { get; set; } // Create, Transfer, Upgrade, Maintenance, Alert
        public string Description { get; set; }
        public DateTime TransactionDate { get; set; }
        public string FormattedDate { get; set; }
    }

    // DTO cho xuất Excel danh sách tài sản
    public class AssetExportDto
    {
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public long? ProjectCode { get; set; }
        public string GroupType { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public long? PO { get; set; }
        public int? POLine { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Decription { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyExpiry { get; set; }
        public string IDKT { get; set; }
        public string Owner { get; set; }
        public string ImagePath { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int? YOM { get; set; }
        public string Manufacturer { get; set; }
        public string OwnerHandle { get; set; }
    }

    public class GateTransferDto
    {
        public long ID { get; set; }
        public string AssetID { get; set; }
        public string AssetName { get; set; }
        public string Location1 { get; set; }
        public string Location2 { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Owner { get; set; }
        public string OwnerName { get; set; }
        public bool Comfirm { get; set; }
        public DateTime? ComfirmDate { get; set; }
        public bool IsMoveOutGate { get; set; }

        public bool? GuardApproveOut { get; set; }
        public DateTime? GuardOutDate { get; set; }
        public string GuardOutBy { get; set; }

        public bool? GuardApproveIn { get; set; }
        public DateTime? GuardInDate { get; set; }
        public string GuardInBy { get; set; }
    }
}