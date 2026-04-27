namespace Model.ERP
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("jobroute_mst")]
    public partial class jobroute_mst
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

        public string wc { get; set; }
        public byte? complete { get; set; }
        public decimal? qty_complete { get; set; }
        public decimal? qty_received { get; set; }
        public decimal? qty_scrapped { get; set; }
        public decimal? qty_moved { get; set; }
        public decimal? Uf_JobOp_NumbOfMoulds { get; set; }
        public decimal? Uf_JobOp_NumbOfProd { get; set; }
        public decimal? Uf_JobOp_ProdCycle { get; set; }
        public decimal? UfNGPercent { get; set; }
        public Int16? Uf_Cavity { get; set; }
        public decimal? Uf_Cycle { get; set; }
        public byte? Uf_Trial { get; set; }

    }

}


