namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DoTestQuestion")]
    public partial class DoTestQuestion
    {
        public long ID { get; set; }
        public long IDTeQ { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateName { get; set; }
        public int PointSum { get; set; }

    }
}
