namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DDS_DMS
    {
        public int ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }
        public int STT { get; set; }
        public int Type { get; set; } //SC or Department
        public string Factory { get; set; }
        public bool Status { get; set; }
        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime? EditDate { get; set; }
    }
}
