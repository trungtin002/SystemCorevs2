namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SDefect")]
    public partial class P5SDefect
    {
        public long ID { get; set; }        
        public long TypeID { get; set; }
        public long PointID { get; set; }
        public long ZoneID { get; set; }
        public string Note { get; set; }
        public string Img { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }
        public string Image2 { get; set; }
        public string Solution { get; set; }
        public DateTime? Deadline { get; set; }
        public bool Fixed { get; set; }
        public bool Checked { get; set; }
        public DateTime? FixDate { get; set; }
        public DateTime? CheckDate { get; set; }
        public string Fixer { get; set; }
        public string Checker { get; set; }
        public string DeadlineHistory { get; set; }
        public string NoteA { get; set; }

    }
}

