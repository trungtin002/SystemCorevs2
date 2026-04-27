namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalLeave")]
    public partial class ProposalLeave
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public DateTime StartTime { get; set; }
        public string StartNote { get; set; }
        public DateTime EndTime { get; set; }
        public string EndNote { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ApprovalDate1 { get; set; }
        public string ApprovalPerson1 { get; set; }
        public bool? Approval1 { get; set; }
        public DateTime? ApprovalDate2 { get; set; }
        public string ApprovalPerson2 { get; set; }
        public bool? Approval2 { get; set; }
        public DateTime? ApprovalDate3 { get; set; }
        public string ApprovalPerson3 { get; set; }
        public bool? Approval3 { get; set; }
        public string Reason { get; set; }
        public string HandoverPer { get; set; }
        public double SumLeave { get; set; }
        public string Type { get; set; }
        public bool Status { get; set; }
    }
}

