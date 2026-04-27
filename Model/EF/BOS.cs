namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BOS")]
    public partial class BOS
    {
        [Key]
        public long ID { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public DateTime Deadline { get; set; }
        public int DeptID { get; set; }
        public string ContentID { get; set; }
        public long TaskID { get; set; }
        public bool ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; } 
    }
    [NotMapped]
    public class BOS1 : BOS
    {
        public string DeptName { get; set; }
        public string ContentName { get; set; }
    }
    [NotMapped]
    public class BOSTracking : BOS
    {
        public int Complete { get; set; }
        public int Late { get; set; }
        public int Count { get; set; }
    }
    [NotMapped]
    public class BOSTrackingAll
    {
        public string DeptName { get; set; }
        public long DeptID { get; set; }
        public int MM { get; set; }
        public int SAFETY { get; set; }
        public int QUALITY { get; set; }
        public int S5 { get; set; }
        public int action { get; set; }
        public int total { get; set; }
    }
    public class BOSReportContent
    {
        public string BOS { get; set; }
        public int OK { get; set; }
        public int NG { get; set; }
    }
    public class BOSDeptTracking
    {
        public long Id {get; set; }
        public string DeptName { get; set; }
        public int OK { get; set; }
        public int NG { get; set; }
        public string Type { get; set; }
        
    }
    public class DeptRate
    {
        public string DeptName { get; set; }
        public double Percentage { get; set; }
    }

}

