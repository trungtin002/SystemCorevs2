namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("TrainingExamPlan")]
    public partial class TrainingExamPlan
    {
        public long ID { get; set; }

        [Required]
        [StringLength(50)]
        public string MaNV { get; set; }

        public long IDExam { get; set; }

        public DateTime Deadline { get; set; }

        public bool Status { get; set; } // Trạng thái: true - đã làm, false - chưa làm

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }
    }
}
