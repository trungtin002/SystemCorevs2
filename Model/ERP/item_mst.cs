namespace Model.ERP
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("item_mst")]
    public partial class item_mst
    {
        [Key]
        [Column(Order = 0)]
        public string site_ref { get; set; }
        [Key]
        [Column(Order = 1)]
        public string item { get; set; }

        public string u_m { get; set; }
        public string description { get; set; }
        public string overview { get; set; }
        public string Uf_ItemGroup { get; set; }
        public string Uf_Mold { get; set; }
        public string Uf_Color { get; set; }
        [StringLength(1)]
        public string abc_code { get; set; }
        [StringLength(10)]
        public string product_code { get; set; }

        [StringLength(1)]
        public string p_m_t_code { get; set; }

        [StringLength(1)]
        public string cost_method { get; set; }
        [StringLength(1)]
        public string matl_type { get; set; }
        [StringLength(1)]
        public string cost_type { get; set; }
        public string Uf_Size { get; set; }
        public decimal? Uf_RunnerWeight { get; set; }
        public decimal? unit_weight { get; set; }
        public string weight_units { get; set; }

    }

}


