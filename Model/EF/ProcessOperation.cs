namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProcessOperation")]
    public partial class ProcessOperation
    {
        public int ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Owner1 { get; set; }

        [StringLength(50)]
        public string Owner2 { get; set; }

        public bool Status { get; set; }

        public int STT { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime EditDate { get; set; }
    }
}
