namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Problem")]
    public partial class Problem
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Detail { get; set; }
        public string Measure { get; set; }
        public string Target { get; set; }
        public string Actual { get; set; }
        public string Type { get; set; }
        public string Type2 { get; set; }
        public string Group3 { get; set; }
        public string Group1 { get; set; }
        public string Group2 { get; set; }
        public DateTime Date1 { get; set; }
        public bool Status { get; set; }
    }
}
