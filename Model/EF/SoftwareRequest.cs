using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("SoftwareRequests")]
    public class SoftwareRequest
    {
        [Key]
        public long ID { get; set; } 

        public string Title { get; set; } 

        public string Reason { get; set; } 

        public int? SaveMoney { get; set; } 

        public string DescriptionSave { get; set; } 
       
        public bool? HasDecision { get; set; }

        [StringLength(250)]
        public string DecisionNo { get; set; }
       

        // ==========================================
        // BƯỚC 2: DUYỆT 1
        // ==========================================
        [StringLength(50)]
        public string Approve1_By { get; set; } 

        public DateTime? Approve1_Date { get; set; }

        public string Approve1_Note { get; set; } 

        // ==========================================
        // BƯỚC 3: ĐÁNH GIÁ SƠ BỘ & DUYỆT 2
        // ==========================================
        public bool? AbilityIT { get; set; } 

        public bool? CoU { get; set; } 

        [StringLength(50)]
        public string Approve2_By { get; set; } 

        public DateTime? Approve2_Date { get; set; }

        public string Approve2_Note { get; set; } 

        // ==========================================
        // BƯỚC 4: THU THẬP YÊU CẦU & ƯỚC TÍNH
        // ==========================================
        public int? EstimateHour { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? TotalMarti { get; set; }  

        public string DescriptCost { get; set; } 

        public string UIRequest { get; set; } // Đường dẫn file tài liệu yêu cầu (UI & Chức năng) đính kèm

        [DataType(DataType.Date)]
        public DateTime? DefineteDate { get; set; }

        [StringLength(50)]
        public string ModifyBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        // ==========================================
        // BƯỚC 5: DUYỆT SONG PHƯƠNG
        // ==========================================
        // Approve 3
        [StringLength(50)]
        public string Approve3_By { get; set; }

        public DateTime? Approve3_Date { get; set; }

        public string Approve3_Note { get; set; } 

        // Approve 4
        [StringLength(50)]
        public string Approve4_By { get; set; }

        public DateTime? Approve4_Date { get; set; }

        public string Approve4_Note { get; set; } 

        // ==========================================
        // BƯỚC 6: THỰC HIỆN THỰC TẾ
        // ==========================================
        public string Implementer { get; set; }

        public int? ActualTime { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? ActualMoney { get; set; }  

        [DataType(DataType.Date)]
        public DateTime? DatePublish { get; set; } 

        // ==========================================
        // BƯỚC 7: DUYỆT 5 (IT MANAGER CLOSE)
        // ==========================================
        [StringLength(50)]
        public string Approve5_By { get; set; } 

        public DateTime? Approve5_Date { get; set; } 

        public string Approve5_Note { get; set; } 

        public int Status { get; set; } 

        [StringLength(50)]
        public string CreateBy { get; set; } 

        [StringLength(50)]
        public string RequestedBy { get; set; }

        public DateTime? CreateDate { get; set; } 

        public bool? Approve1_Status { get; set; } 

        public bool? Approve2_Status { get; set; } 

        public bool? Approve3_Status { get; set; } 

        public bool? Approve4_Status { get; set; } 

        public bool? Approve5_Status { get; set; } 
    }

    public class SoftwareRequestDto
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }
        public string CreateBy { get; set; }
        public string RequestedBy { get; set; }
        public string RequesterFullName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? DefineteDate { get; set; }
    }

    public class SoftwareRequestReportDto
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }
        public string CreateBy { get; set; }
        public string RequestedBy { get; set; }
        public string RequesterFullName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? DefineteDate { get; set; }
        public string CreatorFullName { get; set; }
        public long? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Implementer { get; set; }
        public string DeveloperFullName { get; set; }
        public int? EstimateHour { get; set; }
        public int? ActualTime { get; set; }
        public decimal? TotalMarti { get; set; }
        public decimal? ActualMoney { get; set; }
        public DateTime? DatePublish { get; set; }
    }

    public class SoftwareRequestReportStatsDto
    {
        public int TotalCount { get; set; }
        public int PendingApprovalCount { get; set; }
        public int EstimatingCount { get; set; }
        public int ImplementingCount { get; set; }
        public int DonePendingCloseCount { get; set; }
        public int ClosedCount { get; set; }
        public int RejectedCount { get; set; }
        public int CancelledCount { get; set; }
        public List<DepartmentStatsDto> DepartmentStats { get; set; }
        public List<DeveloperStatsDto> DeveloperStats { get; set; }

        public string HighlightedDeveloperName { get; set; }
        public string HighlightedDeveloperImage { get; set; }
        public string HighlightedDeveloperUsername { get; set; }
        public List<int> HighlightedDeveloperMonthlyCounts { get; set; }
        public int HighlightedDeveloperYear { get; set; }
    }

    public class DepartmentStatsDto
    {
        public string DepartmentName { get; set; }
        public int Count { get; set; }
    }

    public class DeveloperStatsDto
    {
        public string DeveloperName { get; set; }
        public int Count { get; set; }
    }
}
