namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMQuotation2")]
    public partial class CRMQuotationP
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
        public string File { get; set; }
        public string Note { get; set; }
        public string Idea { get; set; }
        public string IDPIC { get; set; }
        public DateTime? FinishDate { get; set; }
        public long IDCus { get; set; }
        public bool InfoC1 { get; set; }
        public bool InfoC2 { get; set; }
        public bool InfoC3 { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string StatusReason { get; set; }                 

    }
}

