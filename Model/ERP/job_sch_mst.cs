namespace Model.ERP
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("job_sch_mst")]
    public partial class job_sch_mst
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

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }       

    }
}


