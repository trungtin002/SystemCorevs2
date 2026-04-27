namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("BOMApprove")]
    public partial class BOMApprove
    {
        public long ID { get; set; }
        public int Type { get; set; } //1: New, 0:version
        public string BOMID { get; set; }
        public int Suffix { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? RDApprove { get; set; }
        public string RDApproveUser { get; set; }
        public DateTime? RDApproveDate { get; set; }
        public string RDAppoveNote { get; set; }
        public bool? BODApprove { get; set; }
        public DateTime? BODApproveDate { get; set; }
        public string BODApproveUser { get; set; }
        public string BODApproveNote { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public string RequestNote { get; set; }
        public string FileResult { get; set; }
    }
    [NotMapped]
    public class BOMApproveDetail : BOMApprove
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
    }
}
