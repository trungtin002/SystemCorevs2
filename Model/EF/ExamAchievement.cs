namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExamAchievement")]
    public partial class ExamAchievement
    {
        public long ID { get; set; }
        public long IDExam { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int Score { get; set; }
        public bool isPass { get; set; }
        public int Times { get; set; }
        public int ExecutionTime { get; set; }
    }
    [NotMapped]
    public class ExamAchievementRanking : ExamAchievement
    {
        public string Name { get; set; }
        public string EmpCode { get; set; }
        public string Img { get; set; }
        public string DeptName { get; set; }
    }
}
