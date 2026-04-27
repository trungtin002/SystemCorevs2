namespace Model.EF
{
    using Model.View;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Exam")]
    public partial class Exam
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
        public string Name { get; set; }
        public string Desciption { get; set; }
        public int CountTime { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
        public long IDExamSet { get; set; }
        public int Benchmark { get; set; }
        public string ListDocument { get; set; }
        public bool IsPublic { get; set; }
        public string Img { get; set; }
    }
    [NotMapped]
    public class Exam1 
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Desciption { get; set; }
        public int CountAll { get; set; }
        public int CountPass { get; set; }
        public int CountTime { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Type { get; set; }
        public long IDExamSet { get; set; }
        public int Benchmark { get; set; }
        public int Status { get; set; }
    }
   

}
