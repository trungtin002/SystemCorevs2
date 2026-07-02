namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HDLD")]
    public partial class HDLD
    {
        public string ID { get; set; }
        public string IDPer { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TypeH { get; set; }
        public bool Printed { get; set; }
        public bool Signed { get; set; }
        public decimal BasicS { get; set; }
        public decimal PerformanceS { get; set; }
        public int? SignTime { get; set; }
    }
    public class HLDDetail
    {
        public long ID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? TypeH { get; set; }
        public decimal? BasicS { get; set; }

        public string ChucVu { get; set; }
        public DateTime? CreateDate { get; set; }
        public string DiaChi { get; set; }
        public string HoTen { get; set; }

        public DateTime? NgayCap { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string NoiCap { get; set; }

        public string PerformanceS { get; set; }
        public string SoCMND { get; set; }
    }
    public class HDLDView1
    {
        public string ID { get; set; }
        public string IDPer { get; set; }
        public string NamePer { get; set; }
        public string TypeName { get; set; }
        public string SignerName { get; set; }
        public string SignerPosition { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? TypeH { get; set; }

    }
    public class CleanRunInfo
    {
        public string RawXml { get; set; }
        public string Text { get; set; }
        public bool IsTextRun { get; set; }
        public int MatchIndex { get; set; }
        public int MatchLength { get; set; }
    }

    public class CleanReplaceSegment
    {
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }
        public string Replacement { get; set; }
    }
}
