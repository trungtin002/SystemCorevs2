namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SPoint")]
    public partial class P5SPoint
    {
        public long ID { get; set; }        
        public long ZoneID { get; set; }
        public long AreaID { get; set; }
        public long CheckID { get; set; }
        public int S1 { get; set; }
        public int S2 { get; set; }
        public int S3 { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Note { get; set; }

    }
}

