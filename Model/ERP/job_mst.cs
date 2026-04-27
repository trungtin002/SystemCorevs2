namespace Model.ERP
{
    using Model.Dao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("job_mst")]
    public partial class job_mst
    {
        [Key]
        [Column(Order = 0)]
        public string site_ref { get; set; }
        [Key]
        [Column(Order = 1)]
        public string job { get; set; }
        [Key]
        [Column(Order = 2)]
        public Int16 suffix { get; set; }

        public string type { get; set; }
        public DateTime? job_date { get; set; }
        public string est_job { get; set; }
        public Int16? est_suf { get; set; }
        public string item { get; set; }
        public decimal qty_released { get; set; }
        public decimal qty_complete { get; set; }
        public decimal qty_scrapped { get; set; }
        public string description { get; set; }
        public string MO_job_description { get; set; }
        public Guid RowPointer { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime RecordDate { get; set; }
        public string stat { get; set; }
        //public decimal? Uf_QtyDay1 { get; set; }
        //public decimal? Uf_QtyDay2 { get; set; }
        //public decimal? Uf_QtyDay3 { get; set; }
        //public decimal? Uf_QtyDay4 { get; set; }
        //public decimal? Uf_QtyDay5 { get; set; }
        //public decimal? Uf_QtyDay6 { get; set; }
        //public decimal? Uf_QtyDay7 { get; set; }
        public string Uf_ApprovalStat { get; set; } //Trạng thái
        public string Uf_PreviousBOM { get; set; } // Mã BOM cũ
        public string Uf_BOMPhase { get; set; } // Draft hay MASS
        public string UfWc { get; set; } // Workcenter
        public string Uf_Note { get; set; } //Note
        public string Uf_Creator { get; set; } //Người tạo
        public string Uf_BOMNum { get; set; } //Số BOM RD tự quản
        //public string Uf_TypePlan { get; set; } //Hoàng Loạt - Mẫu - Rework
      


    }
    [NotMapped]
    public partial class job_mstApprove : job_mst
    {
        public string ItemName { get; set; }
        public int? RDApprove { get; set; }
        public DateTime? RDApproveDate { get; set; }
        public int? BODApprove { get; set; }
        public DateTime? BODApproveDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class FullBOMApprove
    {
        public job_mst BOM { get; set; }
        public job_mst BOMP { get; set; }
        public List<jobmatl_mstJoinItem> BOMMaterial { get; set; }
        public IEnumerable<jobroute_mst> BOMOperation { get; set; }
        public FullBOMApprove(job_mst fitem, List<jobmatl_mstJoinItem> mat, IEnumerable<jobroute_mst> ope)
        {
            BOM = fitem;
            BOMMaterial = mat;
            BOMOperation = ope;
        }
        public FullBOMApprove()
        {
            BOM = null;
            BOMP = null;
            BOMMaterial = null;
            BOMOperation = null;
        }
        public FullBOMApprove GetDetail(string bom, int suffix)
        {
            var full = new FullBOMApprove();
            var dao1 = new job_mstDao();
            var dao2 = new jobmatl_mstDao();
            var dao3 = new jobroute_mstDao();

            var fitem = dao1.ViewDetail(bom, suffix);
            var fitemP = dao1.ViewDetail(bom, suffix-1);
            var mat = dao2.ListByBOMJoinItem(bom, suffix);
            var ope = dao3.ListByBOM(bom, suffix);

            full.BOM = fitem;
            full.BOMP = fitemP;
            full.BOMMaterial = mat;
            full.BOMOperation = ope;
            return full;
        }
    }
    public partial class check_job
    {
        public string job { get; set; }
        public string jobE { get; set; }
        public string jobC { get; set; }
        public int count_materialC { get; set; }
        public int count_materialE { get; set; }
        public int count_materialJ { get; set; }
    }
    public partial class check_jobDetail
    {
        public string job { get; set; }
        public string item { get; set; }
        public string name { get; set; }
        public int amount { get; set; }
        public int um { get; set; }
        public string type { get; set; }
    }
    public class CheckBOMRD
    {
        public string job { get; set; }
        public string type { get; set; }
        public int countMatl { get; set; }
        public int countWC { get; set; }
        public string WC { get; set; }
        public string Malt { get; set; }
        public string MaltName { get; set; }
        public bool status { get; set; }
        public string erro { get; set; }
    }
}


