namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CMMSItem")]
    public partial class CMMSItem
    {
        public long ID { get; set; }

        [StringLength(50)]
        public string IDItem { get; set; }

        [StringLength(500)]
        public string Name { get; set; }

        public long IDLink { get; set; }

        [StringLength(50)]
        public string TypeLink { get; set; }

        public int? Amount { get; set; }

        [StringLength(50)]
        public string DVT { get; set; }

        [Column(TypeName = "text")]
        public string Note { get; set; }
    }
}
