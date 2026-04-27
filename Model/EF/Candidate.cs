namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Candidate")]
    public partial class Candidate
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Year { get; set; }
        public string Phone { get; set; }
        public long PositionID { get; set; }
        public DateTime? InterviewTime { get; set; }
        public bool? Interviewed { get; set; }
        public DateTime? StartDate { get; set; }
        public string FileName { get; set; }
        public string Note1 { get; set; }
        public string Note2 { get; set; }
        public string PersonalID { get; set; }
        public string Source { get; set; }
        public string Address { get; set; }
        public long LevelCV { get; set; }
        public long IDGroup { get; set; }
        public int? CVComment1 { get; set; }
        public int? ContactUV1 { get; set; }
        public string Note3 { get; set; }
        public int? ContactTBP { get; set; }
        public string NameTBP { get; set; }
        public int? CVComment2 { get; set; }
        public string Note5 { get; set; }
        public int? UVAgree1 { get; set; }
        public string Note6 { get; set; }
        public int? ContactUV2 { get; set; }
        public int? UVAgree2 { get; set; }
        public string Note7 { get; set; }
        public int? ResultPV { get; set; }
        public string Presenter { get; set; }
        public string Specialize { get; set; }
        public long? RecuID { get; set; }
    }
}

