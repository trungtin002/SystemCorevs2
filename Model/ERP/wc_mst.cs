namespace Model.ERP
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("wc_mst")]
    public partial class wc_mst
    {
        [Key]
        [Column(Order = 0)]
        public string site_ref { get; set; }
        [Key]
        [Column(Order = 1)]
        public string wc { get; set; }

        public string description { get; set; }
        public Int16? Uf_ClampingForce { get; set; }

    }
}


