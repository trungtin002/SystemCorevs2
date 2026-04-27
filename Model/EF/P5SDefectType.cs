namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SDefectType")]
    public partial class P5SDefectType
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int S1 { get; set; }
        public int S2 { get; set; }
        public int S3 { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }
        public int Order { get; set; }

    }
}

