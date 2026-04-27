namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailOT")]
    public partial class DetailOT
    {
     
        public long ID { get; set; }
        public long IDOT { get; set; }
        public string PerID { get; set; }
        public string Note { get; set; }
        public string Note2 { get; set; }
        public DateTime Date { get; set; }
        public DateTime Date1 { get; set; }
        public DateTime Date2 { get; set; }
        public string Type { get; set; }
        public bool Approved { get; set; }
        public double Time { get; set; }
    }
}
