namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SFTPPermission")]
    public partial class SFTPPermission
    {
        public long ID { get; set; }
        public long IDLink { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        public string Type { get; set; }

        public int Status { get; set; }
    }
    [NotMapped]
    public class SFTPPermission1: SFTPPermission
    {
        public string User { get; set; }
    }
}
