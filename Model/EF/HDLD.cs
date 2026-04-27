namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HDLD")]
    public partial class HDLD
    {
        public string ID { get; set; }
        public string IDPer { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TypeH { get; set; }
        public bool Printed { get; set; }
        public bool Signed { get; set; }
        public decimal BasicS { get; set; }
        public decimal PerformanceS { get; set; }
    }
}
