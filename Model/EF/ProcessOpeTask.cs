namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProcessOpeTask")]
    public partial class ProcessOpeTask
    {
        public long ID { get; set; }

        public long IDProcess { get; set; }

        public long IDOperation { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "text")]
        public string Note { get; set; }

        [StringLength(50)]
        public string Owner { get; set; }
        public long IDTask { get; set; }
        public DateTime Deadline { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime EditDate { get; set; }
    }
}
