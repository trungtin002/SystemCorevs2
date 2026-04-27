namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MMRate")]
    public partial class MMRate
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string UserRated { get; set; }
        public int Point1 { get; set; }
        public int Point2 { get; set; }
        public int Point3 { get; set; }
        public int Point4 { get; set; }
        public int Point5 { get; set; }
        public int Point6 { get; set; }
        public int Point7 { get; set; }
        public int Point8 { get; set; }
        public int Point9 { get; set; }
        public int Point10 { get; set; }
        public int Point11 { get; set; }
        public int Point12 { get; set; }
        public int Point13 { get; set; }
        public int Point14 { get; set; }
        public int Point15 { get; set; }
        public string Comment1 { get; set; }
        public string Comment2 { get; set; }
        public string Comment3 { get; set; }
        public string Comment4 { get; set; }
        public string Comment5 { get; set; }
        public string Comment6 { get; set; }
        public string Comment7 { get; set; }
        public string Comment8 { get; set; }
        public string Comment9 { get; set; }
        public string Comment10 { get; set; }
        public string Comment11 { get; set; }
        public string Comment12 { get; set; }
        public string Comment13 { get; set; }
        public string Comment14 { get; set; }
        public string Comment15 { get; set; }


    }
}

