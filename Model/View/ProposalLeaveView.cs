using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.View
{
    public class ProposalLeave1
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string StartNote { get; set; }
        public string EndNote { get; set; }
        public string Reason { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? Approval { get; set; }
        public string ApprovalPer { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }
        public string IDPer { get; set; }
        public double? NgayPhep { get; set; }



    }
    public class ProposalLeave2
    {
        public string PerID { get; set; }
        public string FullName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }
        public string StartNote { get; set; }
        public string EndNote { get; set; }
        public string Reason { get; set; }
        public bool? Approval { get; set; }
        public string ApprovalPer { get; set; }
        public string Type { get; set; }
    }
}
