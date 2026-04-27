namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("T5SDefect")]
    public partial class T5SDefect
    {
        public long ID { get; set; }
        public long IDZone { get; set; }
        public long IDArea { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Image2 { get; set; }
        public string Solution { get; set; }
        public DateTime? Deadline { get; set; }
        public bool Type1 { get; set; }
        public bool Type2 { get; set; }
        public bool Type3 { get; set; }
        public bool Type4 { get; set; }
        public bool Type5 { get; set; }
        public bool Fixed { get; set; }
        public bool Checked { get; set; }
        public DateTime? FixDate { get; set; }
        public DateTime? CheckDate { get; set; }
        public string Fixer { get; set; }
        public string Checker { get; set; }
        public string DeadlineHistory { get; set; }
        public string NoteA { get; set; }
        public bool Status { get; set; }
    }
}

