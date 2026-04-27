using Model.View;

namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Item")]
    public partial class Item
    {
        [Key]
        [StringLength(50)]
        public string ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string UM { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public int? Min { get; set; }
        public int? Max { get; set; }
        public int? LeadTime { get; set; }
        public int? MOQ { get; set; }
        public string Img { get; set; }
        public string Note { get; set; }
        public string ProductCode { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Type2 { get; set; }
        public bool Status { get; set; }
        public DateTime? ModifyDateF { get; set; }
        public string ID2 { get; set; }
        public string Name2 { get; set; }
        public string Name3 { get; set; }
        public string Resource { get; set; }
        public string History { get; set; }
        public double? QtyInLot1 { get; set; }
        public double? QtyInLot2 { get; set; }
        public string Uf_Color { get; set; }
        public decimal? Uf_CoverageArea { get; set; }
        public string Uf_CoverageAreaUnit { get; set; }
        public string Uf_Mold { get; set; }
        public string Uf_ProcessNum { get; set; }
        public string Uf_ProjectNum { get; set; }
        public decimal? Uf_RunnerWeight { get; set; }
        public string Uf_Size { get; set; }
        public decimal? Uf_Thickness1 { get; set; }
        public decimal? Uf_Thickness2 { get; set; }
        public decimal? Uf_Thickness3 { get; set; }
        public decimal? Uf_Thickness4 { get; set; }
        public string Uf_ThicknessUnit { get; set; }
        public decimal? unit_weight { get; set; }
        public string weight_units { get; set; }



    }
    public partial class ItemTam
    {
        public string Name { get; set; }
        public string ProductCode { get; set; }
        public string UM { get; set; }
        public string Type { get; set; }
        public string TypeItem { get; set; }
        public string Source { get; set; }
        public string ABCCode { get; set; }
        public string CodeType { get; set; }
        public string CodeMethod { get; set; }
        public string ItemGroup { get; set; }
        public string ItemCode { get; set; }

    }
    


}
