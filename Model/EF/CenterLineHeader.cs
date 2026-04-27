namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CenterLineHeader")]
    public partial class CenterLineHeader
    {
        public long ID { get; set; }        
        public long DevID { get; set; }
        public string DevGroup { get; set; }
        public string ItemID { get; set; }
        public string FileAttack { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Approved1 { get; set; }
        public string ApproveName1 { get; set; }
        public DateTime? ApproveDate1 { get; set; }
        public bool Approved2 { get; set; }
        public string ApproveName2 { get; set; }
        public DateTime? ApproveDate2 { get; set; }
        public bool Status { get; set; }

    }
}

