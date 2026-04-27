namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExamQuestion")]
    public partial class ExamQuestion
    {
        public long ID { get; set; }
        public long IDExam { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }
        public string Img { get; set; }
        public int Point { get; set; }
        public int Level { get; set; }
        public int Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
}
