using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.EF
{
    [Table("AssetComponer")]
    public class AssetComponer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; } // Khóa chính (bigint)

        public string ItemID { get; set; } // Mã linh kiện/thiết bị (nvarchar(max))

        public long? ProCode { get; set; } // Mã quy trình/dự án (bigint)

        public long? PO { get; set; } // Số PO (bigint)

        public string POLine { get; set; } // Dòng trong PO (nvarchar(max))

        public string IDAsset { get; set; } // ID của tài sản liên quan (nvarchar)

        public int? IDFast { get; set; } // ID tích hợp từ hệ thống Fast (int)

        [StringLength(50)]
        public string CreateBy { get; set; } // Người tạo (nvarchar(50))

        public DateTime? CreateDate { get; set; } // Ngày tạo (date)
    }

    public class AssetComponerViewModel
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public long? ProCode { get; set; }
        public long? PO { get; set; }
        public string POLine { get; set; }
        public string IDAsset { get; set; }
        public int? IDFast { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
