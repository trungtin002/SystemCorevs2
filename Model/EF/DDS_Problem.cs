namespace Model.EF
{
    using Model.Dao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DDS_Problem
    {
        public long ID { get; set; }
        public DateTime Date { get; set; }
        public int IDMeas { get; set; }
        public int IDLine { get; set; }
        public string IDFac { get; set; }
        public string Problem { get; set; }
        public string Attach { get; set; }
        public bool Status { get; set; }
        public long IDTask { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string EditBy { get; set; }
        public DateTime? EditDate { get; set; }
    }
    [NotMapped]
    public class DDS_Problem1 : DDS_Problem
    {
        public string LineName { get; set; }
        public bool StatusTask { get; set; }
    }
    [NotMapped]
    public class DDS_Problem2 : DDS_Problem
    {
        public string MeaName { get; set; }
        public string LineName { get; set; }
        public string NameFac { get; set; }
        public string Owner { get; set; }
        public string Action { get; set; }
        public DateTime DeadLine { get; set; }

    }
    public class TaskProblem
    {
        public long ID { get; set; }
        public string Action { get; set; }
        public string LineName { get; set; }
        public string Owner { get; set; }
        public DateTime Duedate { get; set; }
    }
}
