namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SFTPLog")]
    public partial class SFTPLog
    {
        public long ID { get; set; }
        public string Users { get; set; }
        public DateTime Time { get; set; }
        public int Status { get; set; }
        public string Type { get; set; }
        public long IDlink { get; set; }
    }
}
