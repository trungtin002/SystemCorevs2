namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AllRate")]
    public partial class AllRate
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int Point11 { get; set; }
        public int Point12 { get; set; }
        public int Point13 { get; set; }
        public int Point14 { get; set; }
        public int Point15 { get; set; }
        public int Point16 { get; set; }
        public int Point17 { get; set; }
        public int Point18 { get; set; }
        public int Point21 { get; set; }
        public int Point22 { get; set; }
        public int Point23 { get; set; }
        public int Point24 { get; set; }
        public int Point31 { get; set; }
        public int Point32 { get; set; }
        public int Point33 { get; set; }
        public int Point41 { get; set; }
        public int Point42 { get; set; }
        public int Point43 { get; set; }
        public int Point44 { get; set; }
        public int Point51 { get; set; }
        public int Point52 { get; set; }
        public int Point53 { get; set; }
        public int Point54 { get; set; }
        public int Point55 { get; set; }
        public int Point56 { get; set; }
        public int Point61 { get; set; }
        public int Point62 { get; set; }
        public int Point71 { get; set; }
        public int Point72 { get; set; }
        public int Point73 { get; set; }
        public int Point74 { get; set; }
        public int Point81 { get; set; }
        public int Point82 { get; set; }
        public int Point83 { get; set; }
        public int Point91 { get; set; }
        public int Point92 { get; set; }
        public int PointA1 { get; set; }
        public int PointA2 { get; set; }
        public int PointA3 { get; set; }
        public int PointB1 { get; set; }
        public int PointB2 { get; set; }
        public int PointB3 { get; set; }
        public string Comment1 { get; set; }
        public string Comment2 { get; set; }
        public string Comment3 { get; set; }

    }
}

