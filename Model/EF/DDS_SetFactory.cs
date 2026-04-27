namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SetFactory")]
    public partial class SetFactory
    {
        [StringLength(50)]
        public string ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }

        public bool? Status { get; set; }
    }
}
