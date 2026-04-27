namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Resignation")]
    public partial class Resignation
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public string Note1 { get; set; }
        public DateTime DateSign1 { get; set; }
        public DateTime? DateSign2 { get; set; }
        public DateTime? DateSign3 { get; set; }
        public DateTime DateSign4 { get; set; }
        public DateTime? DateSign5 { get; set; }
        public string Note2 { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }
        public bool Compliance1 { get; set; }
        public bool Compliance2 { get; set; }

        
    }
}
