namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WorkPlan")]
    public partial class WorkPlan
    {
        [Key]
        public long ID { get; set; }

        public DateTime CreateDate { get; set; }

        [StringLength(500)]
        public string Subject { get; set; }

        [Column(TypeName = "ntext")]
        public string Detail { get; set; }

        public DateTime DeadLine { get; set; }

        public bool Alert { get; set; }
        public bool Finished { get; set; }
        public bool Confirmed { get; set; }

        [StringLength(500)]
        public string ListUser { get; set; }
        [StringLength(50)]
        public string CreateBy { get; set; }
        public long? IDMeeting { get; set; }
    }
}
