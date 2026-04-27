namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    [Table("MindMap")]
    public partial class MindMap
    {
        public long ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }
        public string Value { get; set; }
        public string ShareUser { get; set; }
        public string ShareDep { get; set; }
        public string Img { get; set; }

        public bool Status { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime? EditDate { get; set; }
    }
}
