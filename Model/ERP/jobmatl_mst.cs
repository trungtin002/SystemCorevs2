namespace Model.ERP
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("jobmatl_mst")]
    public partial class jobmatl_mst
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
        [Key]
        [Column(Order = 3)]
        public int oper_num { get; set; }
        [Key]
        [Column(Order = 4)]
        public Int16 sequence { get; set; }

        public String units { get; set; }
        public string item { get; set; }
        public string u_m { get; set; }
        public string description { get; set; }
        public decimal? matl_qty { get; set; }
        public decimal? matl_qty_conv { get; set; }
        public decimal? matl_cost_conv { get; set; }
        public decimal? scrap_fact { get; set; }
        public string Uf_JobMatl_AdditionResFlag { get; set; }
        public string Uf_JobMatl_ControlSupply { get; set; }
        public string Uf_JobMatl_AdjustResFlag { get; set; }
        public string Uf_JobMatl_ItemLongDesc { get; set; }
        public decimal? Uf_JobMatl_MulQty { get; set; }
        public decimal? Uf_JobMatl_MulQtyFlag { get; set; }
        public string Uf_JobMatl_NonItemFlags { get; set; }
        public string Uf_JobMatl_PMTCode { get; set; }
        public string Uf_JobMatl_RefResNum { get; set; }
        public int? Uf_JobMatl_RefResSeq { get; set; }
        public int? Uf_JobMatl_RefTask { get; set; }
        public decimal? Uf_JobMatl_TmpAdjQty { get; set; }
        public decimal? Uf_JobMatl_TmpInitQty { get; set; }
        public decimal? Uf_JobMatl_TmpRetQty { get; set; }
        public string Uf_MatDesc { get; set; }
        public decimal? Uf_BarrelCleaningQty { get; set; }
        public string Uf_Color { get; set; }
        public decimal? Uf_MixingQty { get; set; }
        public decimal? Uf_TrialQty { get; set; }


    }
    [NotMapped]
    public class jobmatl_mstJoinItem : jobmatl_mst
    {
        public string Uf_Size { get; set; }
    }
}


