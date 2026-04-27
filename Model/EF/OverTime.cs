namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OverTime")]
    public partial class OverTime
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Reason { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime Date1 { get; set; }
        public DateTime Date2 { get; set; }
        public bool  Approval1 { get; set; }
        public DateTime? ApprovalDate1 { get; set; }
        public string ApprovalName1 { get; set; }
        public bool Approval2 { get; set; }
        public DateTime? ApprovalDate2 { get; set; }
        public string ApprovalName2 { get; set; }
        public bool Approval3 { get; set; }
        public DateTime? ApprovalDate3 { get; set; }
        public string ApprovalName3 { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }

    }
}
