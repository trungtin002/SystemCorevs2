namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMQuotationDetail")]
    public partial class CRMQuotationDetail
    {
        [Key]
        public long ID { get; set; }
        public long IDQuo { get; set; }
        public string IDOpe { get; set; }
        public int Quantity { get; set; }
        public string OperName { get; set; }
        public string Owner { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? Deadline { get; set; }
        public string Note { get; set; }
        public int? Stt { get; set; }
        public int Priority { get; set; }
        public string InfoT1 { get; set; }
        public string InfoT2 { get; set; }
        public string InfoT3 { get; set; }
        public string InfoT4 { get; set; }
        public double? InfoD1 { get; set; }
        public double? InfoD2 { get; set; }
        public double? InfoD3 { get; set; }
        public double? InfoD4 { get; set; }
        public bool InfoC1 { get; set; }
        public bool InfoC2 { get; set; }
        public bool InfoC3 { get; set; }
        public bool InfoC4 { get; set; }
        public bool InfoC5 { get; set; }
        public bool InfoC6 { get; set; }
        public int? SumTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public bool Completed { get; set; }
        public long? IdTask { get; set; }
        public int Status { get; set; }
        public bool Pending { get; set; }
        public string NoteO { get; set; }
    }
}
