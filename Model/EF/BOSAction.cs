namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BOSAction")]
    public partial class BOSAction
    {
        [Key]
        public long ID { get; set; }
        public string FacID { get; set; }
        public int DeptID { get; set; }
        public long BOSID { get; set; }
        public string PerID { get; set; }
        public long ContentID { get; set; }
        public int PointOK { get; set; }
        public int PointNG { get; set; }
        public string Note { get; set; }
        public bool Mobile { get; set; }
        public DateTime Date { get; set; }
        public string CreateBy { get; set; }
    }
    [NotMapped]
    public class BOSAction1 : BOSAction
    {
        public string DeptName { get; set; }
        public string ContentName { get; set; }
        public string TypeName { get; set; }
        public bool Late { get; set; }
        public bool CheckDept { get; set; }
        public bool CheckBOS { get; set; }
    }
    [NotMapped]
    public class BOSActionReport
    {
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string Type { get; set; }
        public long ContentID { get; set; }
        public string ContentName { get; set; }
        public int DeptID { get; set; }
        public string DeptName { get; set; }
        public long BOSID { get; set; }
        public string FacID { get; set; }
        public int ScoreOK { get; set; }
        public int ScoreNG { get; set; }
        public int Count { get; set; }
    }
    public partial class BOSActionIndex3
    {
    
        public long ID { get; set; }
        public string FacID { get; set; }
        public int DeptID { get; set; }
        public string DeptName { get; set; }
        public long BOSID { get; set; }
        public string PerID { get; set; }
        public long ContentID { get; set; }
        public string ContentName { get; set; }
        public string ContentType { get; set; }
        public int PointOK { get; set; }
        public int PointNG { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }
        public string CreateBy { get; set; }
    }
}

