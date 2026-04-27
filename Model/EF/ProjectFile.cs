namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProjectFile")]
    public partial class ProjectFile
    {
        public long ID { get; set; }
        public long IDPro { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public DateTime ApplyDate { get; set; }
        public string FileName { get; set; }
        public string Version { get; set; }
        
    }
}
