namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExamSet")]
    public partial class ExamSet
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string Desciption { get; set; }
        public int Status { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    [NotMapped]
    public class ExamSet1 : ExamSet
    {
        public int CountQ { get; set; }
    }
}
