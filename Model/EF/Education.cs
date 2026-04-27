namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Education")]
    public partial class Education
    {
        public long ID { get; set; }
        public double Time { get; set; }
        public DateTime StartDate { get; set; }
        public string TypeEducate { get; set; }
        public string MasterName { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public long IDCom { get; set; }
    }
}
