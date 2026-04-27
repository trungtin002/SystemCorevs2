namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExamAction")]
    public partial class ExamAction
    {
        public long ID { get; set; }
        public long IDExam { get; set; }
        public long TimeID { get; set; }
        public long IDQue { get; set; }
        public long Answer { get; set; }

    }
    [NotMapped]
    public class ExamActionUser : ExamAction
    {
        public string NameExam { get; set; }
        public bool isPass { get; set; }
        public int CountAction { get; set; }
        public int Score { get; set; }
    }
}
