namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SCheck")]
    public partial class P5SCheck
    {
        public long ID { get; set; }        
        public long AreaID { get; set; }
        public double Point { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }

    }
}

