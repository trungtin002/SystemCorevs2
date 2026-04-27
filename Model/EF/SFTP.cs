namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SFTP")]
    public partial class SFTP
    {
        public long ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }

        [StringLength(500)]
        public string LinkFile { get; set; }

        public int? Status { get; set; }

        [Column(TypeName = "text")]
        public string Note { get; set; }

        public int? Type { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime? EditDate { get; set; }
        public string NameShow { get; set; }
        public long? SizeKB { get; set; }
        public string TypeFile { get; set; }
    }
    [NotMapped]
    public class SFTP1: SFTP
    {
        public int TypePer { get; set; }
    }
}
