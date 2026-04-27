namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CMMSPlan")]
    public partial class CMMSPlan
    {
        public long ID { get; set; }

        public long? IDDevice { get; set; }

        [StringLength(500)]
        public string Name { get; set; }

        public DateTime Deadline { get; set; }

        [StringLength(200)]
        public string Staff { get; set; }
        public long IDCategory { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
        public int Status { get; set; }
        public string StaffPerform { get; set; }
        public DateTime? DatePerform { get; set; }
    }
    [NotMapped]
    public partial class CMMSPlan1 : CMMSPlan
    {
        public string NameCategory { get; set; }
        public string NameDevice { get; set; }
    }
    public partial class CMMSPlanChart
    {
        public long ID { get; set; }
        public long? IDDevice { get; set; }
        public string Name { get; set; }
        public string NameDevice { get; set; }
        public string Staff { get; set; }
        public long? IDCategory { get; set; }
        public int Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? PerformDate { get; set; }
        public string CreateBy { get; set; }
    }
    public partial class CMMSPlan2
    {
        public long ID { get; set; }
        public string Name { get; set; }
    }
    public partial class CMMSPlan3
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime? Deadline { get; set; }
        public string Staff { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
        public int Status { get; set; }
        public string StaffPerform { get; set; }
        public DateTime? DatePerform { get; set; }
    }
}
