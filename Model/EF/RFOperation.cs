namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RFOperation")]
    public partial class RFOperation
    {
        [Key]
        public long ID { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
        public bool Status { get; set; }
        public int Stt { get; set; }
        public string Owner2 { get; set; }
        public string Owner3 { get; set; }
        public string Owner4 { get; set; }
        public string Owner5 { get; set; }
    }
}
