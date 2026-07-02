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

    [NotMapped]
    public class ExamIndex
    {
        // ID của bài thi
        public long ID { get; set; }

        // Tên bài thi
        public string Name { get; set; }

        // Điểm chuẩn đạt bài thi
        public int Benchmark { get; set; }

        // Tài khoản người tạo
        public string CreateBy { get; set; }

        // Mô tả bài thi
        public string Desciption { get; set; }

        // Danh sách tài liệu đính kèm dạng chuỗi
        public string ListDocument { get; set; }

        // Trạng thái bài thi (0: Đóng, 1: Mở, ...)
        public int Status { get; set; }

        // Biến kiểm tra bổ trợ
        public bool Check { get; set; }

        // Số lượng tài liệu đính kèm
        public int CountDoc { get; set; }

        // Danh sách tài liệu chi tiết phục vụ hiển thị
        public List<DocumentView2> ListDoc { get; set; }
    }
}
