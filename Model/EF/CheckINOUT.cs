namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CheckINOUT")]
    public partial class CheckINOUT
    {
        public long ID { get; set; }
        public string PerID { get; set; } 
        public DateTime? TimeIN { get; set; }
        public DateTime? TimeOUT { get; set; }
        public string Location { get; set; }
        public double SUMTime { get; set; }
        public string Note { get; set; }
    }
    [NotMapped]
    public class CheckINOUTIndex : CheckINOUT
    {       
        public string FullName { get; set; }
        public string Img { get; set; }       
    }
}
